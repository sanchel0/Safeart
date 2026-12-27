using BE;
using DAL;
using Services;
using Services.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL
{
    public class FamiliaBLL
    {
        PermisoDAL _permiso;

        public FamiliaBLL()
        {
            _permiso = new PermisoDAL();
            TableName = "Permisos";
        }

        public string TableName { get; set; } = string.Empty;

        public void Existe(Tipo tipo, string nombre)
        {
            // Obtenemos ambas listas para asegurar unicidad global en todo el sistema de perfiles
            List<PermisoCompuesto> familias = GetAllFamilias();
            List<PermisoCompuesto> roles = GetAllRoles();

            // Verificamos si el nombre ya existe en cualquiera de los dos catálogos
            bool existeEnFamilias = familias.Any(f => f.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            bool existeEnRoles = roles.Any(r => r.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (existeEnFamilias || existeEnRoles)
            {
                throw new ValidationException(ValidationErrorType.DuplicateName);
            }
        }

        public List<PermisoCompuesto> GetAllFamilias()
        {
            return _permiso.GetAllFamilias();
        }

        private void ValidarNombre(PermisoCompuesto permiso)
        {
            string nombre = permiso.Nombre?.Trim();

            if (string.IsNullOrEmpty(nombre))
                throw new Exception("El nombre es obligatorio.");

            // Empieza con letra; admite letras, números, espacios, guion y guion bajo
            if (nombre.Length < 3 || nombre.Length > 50 ||
                !Regex.IsMatch(nombre, @"^\p{L}[\p{L}\p{Nd} _\-]*$"))
                throw new Exception("El nombre debe tener 3 a 50 caracteres.");

            bool repetido = GetAllFamilias().Concat(GetAllRoles()).Any(p =>
                p.Codigo != permiso.Codigo &&
                p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (repetido)
                throw new Exception("Nombre repetido.");

            permiso.Nombre = nombre;
        }

        public List<PermisoCompuesto> GetAllRoles()
        {
            return _permiso.GetAllRoles();
        }

        public void Create(PermisoCompuesto permisoCompuesto)
        {
            ValidarNombre(permisoCompuesto);
            Existe(permisoCompuesto.Tipo, permisoCompuesto.Nombre);
            ValidarEstructuraSegura(permisoCompuesto);

            _permiso.Create(permisoCompuesto);
            UpdateDV(permisoCompuesto);
            EventoBLL.Insert(Operacion.CrearPermiso, null, EventoBLL.FormatearDetalleId(permisoCompuesto?.Codigo));
        }

        //Update DV para tabla Permisos
        private void UpdateDV(PermisoCompuesto permiso)
        {
            var dvBLL = new DigitoVerificadorBLL();
            dvBLL.UpdateDV(permiso.Codigo.ToString(), TableName);
            UpdateCompositeDV(permiso);
            new DigitoVerificadorBLL().RecalculateTableDV("Permisos");
            new DigitoVerificadorBLL().RecalculateTableDV("PermisosPermisos");
        }

        //Update DV para tabla PermisosPermisos
        private void UpdateCompositeDV(PermisoCompuesto permiso)
        {
            var dvBLL = new DigitoVerificadorBLL();

            foreach (var hijo in permiso.Hijos)
            {
                var pk = new Dictionary<string, string>
                {
                    { "PermisoPadreCod", permiso.Codigo.ToString() },
                    { "PermisoHijoCod", hijo.Codigo.ToString() }
                };

                dvBLL.UpdateDV(pk, "PermisosPermisos");
            }
        }

        public void Update(PermisoCompuesto permisoCompuesto)
        {
            ValidarNombre(permisoCompuesto);
            ValidarEstructuraSegura(permisoCompuesto);

            PermisoCompuesto actual = _permiso.GetById(permisoCompuesto.Codigo);

            string[] protegidos = { "Cliente", "Artista", "Administrador", "Webmaster", "Contingencia" };

            if (actual != null && protegidos.Contains(actual.Nombre) &&
                actual.Nombre != permisoCompuesto.Nombre)
                throw new Exception("No se puede cambiar el nombre de un rol del sistema.");

            if (actual != null && actual.Activo && !permisoCompuesto.Activo)
                ValidarPuedeDesactivar(permisoCompuesto);

            _permiso.Update(permisoCompuesto);
            UpdateDV(permisoCompuesto);
            EventoBLL.Insert(Operacion.ModificarPermiso, null, EventoBLL.FormatearDetalleId(permisoCompuesto?.Codigo));
        }

        public void Delete(PermisoCompuesto permisoCompuesto)//NO SE USA, XQ ES BORRADO FISICO
        {
            // NUEVO: se permite borrar aunque esté anidado, salvo que deje vacío a algún padre
            ValidarQueNingunPadreQuedeVacio(permisoCompuesto.Codigo);

            // El DAL sigue validando: familia protegida (Check) y rol en uso por usuarios (IsRoleInUse)
            _permiso.Delete(permisoCompuesto.Codigo);

            new DigitoVerificadorBLL().UpdateDVVOnly(TableName);
            new DigitoVerificadorBLL().UpdateDVVOnly("PermisosPermisos");
            EventoBLL.Insert(Operacion.EliminarPermiso);
        }

        public PermisoCompuesto GetById(int pId)
        {
            PermisoCompuesto permiso = _permiso.GetById(pId);
            return permiso;
        }

        public PermisoCompuesto GetClientRole()
        {
            return _permiso.GetByName("Cliente");
        }

        // Busca un rol por nombre (null si no existe)
        public PermisoCompuesto GetRoleByName(string nombre)
        {
            return _permiso.GetByName(nombre);
        }

        public void GetPermisosByRol(PermisoCompuesto pRol)
        {
            List<Permiso> permisos = _permiso.GetPermisosByRol(pRol.Codigo);
            foreach (var p in permisos)
            {
                pRol.Add(p);
            }
        }

        public void AsignarPermiso(PermisoCompuesto permisoCompuesto, Permiso permiso)
        {
            permisoCompuesto.Add(permiso);
        }

        // ================= VALIDACIONES DE COMPOSITE =================

        // true si el permiso contiene al menos una Patente, directa o indirecta (vía subfamilias).
        // codExcluido: ignora ese código y todo lo que cuelga de él (se usa al simular un Delete).
        // El HashSet evita recursiones infinitas si hubiera ciclos.
        private bool TieneAlMenosUnaPatente(Permiso permiso, int codExcluido = -1, HashSet<int> visitados = null)
        {
            if (permiso == null) return false;

            visitados = visitados ?? new HashSet<int>();
            if (permiso.Codigo != 0 && !visitados.Add(permiso.Codigo))
                return false;

            foreach (Permiso hijo in permiso.Hijos)
            {
                if (codExcluido != -1 && hijo.Codigo == codExcluido)
                    continue;

                if (hijo.Tipo == Tipo.Patente)
                    return true;

                if (hijo is PermisoCompuesto && hijo.Activo && TieneAlMenosUnaPatente(hijo, codExcluido, visitados))
                    return true;
            }

            return false;
        }

        private void ValidarContienePatente(PermisoCompuesto permiso)
        {
            if (!TieneAlMenosUnaPatente(permiso))
                throw new Exception("Debe contener al menos una patente, ya sea de forma directa o a través de una familia.");
        }

        // Antes de eliminar 'cod', verifica que ningún perfil que lo contiene quede sin patentes
        private void ValidarQueNingunPadreQuedeVacio(int cod)
        {
            foreach (int codPadre in _permiso.GetCodigosPadres(cod))
            {
                PermisoCompuesto padre = _permiso.GetById(codPadre);
                if (padre == null) continue;

                if (!TieneAlMenosUnaPatente(padre, cod))
                    throw new Exception("No se puede eliminar: quedaría sin ninguna patente.");
            }
        }

        private bool ContieneCiclo(PermisoCompuesto padre, int codigoHijoBuscado, HashSet<int> visitados = null)
        {
            if (padre == null) return false;

            visitados = visitados ?? new HashSet<int>();
            if (!visitados.Add(padre.Codigo)) return false;

            foreach (var hijo in padre.Hijos)
            {
                // Si el hijo coincide con el código que estamos buscando, hay un ciclo directo
                if (hijo.Codigo == codigoHijoBuscado)
                    return true;

                // Si el hijo es compuesto, exploramos recursivamente hacia abajo
                if (hijo is PermisoCompuesto comp && ContieneCiclo(comp, codigoHijoBuscado, visitados))
                    return true;
            }

            return false;
        }

        private void ValidarEstructuraSegura(PermisoCompuesto permiso)//Solo se usa en Create y Update ya que ahí se peude crear ciclos, pero en delete no se crea, se elimina.
        {
            // 1. Validar que no se agregue a sí mismo directamente
            foreach (var hijo in permiso.Hijos)
            {
                if (hijo.Codigo == permiso.Codigo)
                {
                    throw new Exception("El perfil no puede asignarse a sí mismo como hijo.");
                }

                // 2. Validar ciclos indirectos (ej: A -> B -> A)
                if (hijo is PermisoCompuesto compHijo && ContieneCiclo(compHijo, permiso.Codigo))
                {
                    throw new Exception("No se puede asignar porque generaría una referencia circular.");
                }
            }

            // 3. Validar que tenga al menos una patente
            if (!TieneAlMenosUnaPatente(permiso))
            {
                throw new Exception("Debe contener al menos una patente, ya sea de forma directa o a través de una familia.");
            }
        }

        private void ValidarPuedeDesactivar(PermisoCompuesto permiso)
        {
            if (permiso.Tipo == Tipo.Rol && _permiso.IsRoleInUse(permiso.Codigo))
                throw new Exception("No se puede desactivar el rol porque está en uso por uno o más usuarios.");

            ValidarQueNingunPadreQuedeVacio(permiso.Codigo);
        }

        // Baja lógica
        public void Desactivar(PermisoCompuesto permiso)
        {
            ValidarPuedeDesactivar(permiso);

            _permiso.SetActivo(permiso.Codigo, false);
            new DigitoVerificadorBLL().UpdateDV(permiso.Codigo.ToString(), TableName);
            EventoBLL.Insert(Operacion.ModificarPermiso, null, EventoBLL.FormatearDetalleId(permiso?.Codigo));
            new DigitoVerificadorBLL().RecalculateTableDV("Permisos");
            new DigitoVerificadorBLL().RecalculateTableDV("PermisosPermisos");
        }

        public void Activar(PermisoCompuesto permiso)
        {
            _permiso.SetActivo(permiso.Codigo, true);
            new DigitoVerificadorBLL().UpdateDV(permiso.Codigo.ToString(), TableName);
            EventoBLL.Insert(Operacion.ModificarPermiso, null, EventoBLL.FormatearDetalleId(permiso?.Codigo));
            new DigitoVerificadorBLL().RecalculateTableDV("Permisos");
            new DigitoVerificadorBLL().RecalculateTableDV("PermisosPermisos");
        }
    }
}