using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DigitoVerificadorBLL
    {
        DigitoVerificadorDAL _dal;
        private List<DigitoVerificadorBE> _calculatedDVs;
        string calculatedStringDVH;
        string calculatedStringDVV;

        private const string TablaControl = "DigitosVerificadores";
        private bool _controlFaltante;
        private List<string> _controlProblemas = new List<string>();

        public List<string> InvalidTables;
        public bool BaseDatosEliminada { get; private set; }
        public Dictionary<string, Dictionary<string, List<string>>> Inconsistencias { get; private set; }

        public DigitoVerificadorBLL()
        {
            _dal = new DigitoVerificadorDAL();
            _calculatedDVs = new List<DigitoVerificadorBE>();
            InvalidTables = new List<string>();
            Inconsistencias = new Dictionary<string, Dictionary<string, List<string>>>();
        }

        public void UpdateDV(string id, string tableName)
        {
            string[] fila = _dal.GetDataFromTableById(tableName, id);
            _dal.UpdateDVH(tableName, id, CalcularDVH(fila));
            UpdateDVVOnly(tableName);
        }

        public void UpdateDV(Dictionary<string, string> ids, string tableName)
        {
            // Obtiene registro (PK simple o compuesta)
            string[] fila = _dal.GetDataFromTableById(tableName, ids);

            // Calcula DVH
            string dvh = CalcularDVH(fila);

            // Actualiza DVH usando todas las PK
            _dal.UpdateDVH(tableName, ids, dvh);

            UpdateDVVOnly(tableName);
        }

        //Llamar desde fuera cuando se hace delete unicamente.
        public void UpdateDVVOnly(string tableName)
        {
            var dvhs = _dal.GetDVHsFromTable(tableName);
            _dal.UpdateDVV(tableName, CalcularDVV(dvhs));
        }

        [DebuggerStepThrough]
        public string CalcularDVH(string[] filaConCampos)
        {
            var datosParaHash = filaConCampos.Take(filaConCampos.Length - 1);

            string concatenado = string.Concat(datosParaHash);

            return CryptoManager.Hash(concatenado);
        }

        [DebuggerStepThrough]
        public string CalcularDVV(List<string> dvhs)
        {
            if (dvhs == null || dvhs.Count == 0)
                return string.Empty;

            var concatenado = string.Concat(dvhs.OrderBy(d => d));

            string dvv = CryptoManager.Hash(concatenado);

            return dvv;
        }

        // Recalcula y repara los dígitos verificadores (DVH y DVV) de UNA SOLA TABLA específica
        public void RecalculateTableDV(string tableName)
        {
            if (!_dal.GetTableNames().Contains(tableName))
                throw new ArgumentException("Error en el recálculo de DV.");

            foreach (var fila in _dal.GetTableData(tableName))
                _dal.UpdateDVHForRow(tableName, fila, CalcularDVH(fila));

            UpdateDVVOnly(tableName);
        }

        public void RecalculateAllDVs()
        {
            foreach (string tableName in _dal.GetTableNames())
                RecalculateTableDV(tableName);
        }

        private bool VerificarBaseDatosExiste()
        {
            bool existe = _dal.DatabaseExists("SafeArtDB");
            BaseDatosEliminada = !existe;
            return existe;
        }

        private void VerificarTodo()
        {
            Inconsistencias = new Dictionary<string, Dictionary<string, List<string>>>();
            _controlProblemas = new List<string>();

            // 1. ¿Existe la tabla de control?
            _controlFaltante = !_dal.TableExists(TablaControl);
            if (_controlFaltante)
            {
                Inconsistencias[TablaControl] = new Dictionary<string, List<string>>
        {
            { "Missing", new List<string> { TablaControl } }
        };
            }

            // 2. Verificar cada tabla (si falta alguna, se reporta y se sigue)
            foreach (var tabla in _dal.GetTableNames())
            {
                if (!_dal.TableExists(tabla))
                {
                    Inconsistencias[tabla] = new Dictionary<string, List<string>>
            {
                { "Missing", new List<string> { tabla } }
            };
                    continue;
                }

                VerificarInconsistencias(tabla);
            }

            // 3. Problemas detectados en la tabla de control (DVV alterado, cantidad alterada, fila borrada)
            if (!_controlFaltante && _controlProblemas.Any())
            {
                Inconsistencias[TablaControl] = new Dictionary<string, List<string>>
        {
            { "Control", _controlProblemas.Distinct().ToList() }
        };
            }
        }

        public void VerificarInconsistencias(string tableName)
        {
            string ceros = new string('0', 64);
            var filas = _dal.GetTableData(tableName);
            var actuales = filas.Select(f => _dal.ObtenerClave(tableName, f)).ToList();

            var agregados = filas.Where(f => f.Last() == ceros)
                                 .Select(f => _dal.ObtenerClave(tableName, f)).ToList();
            var modificados = filas.Where(f => f.Last() != ceros && f.Last() != CalcularDVH(f))
                                   .Select(f => _dal.ObtenerClave(tableName, f)).ToList();
            var eliminados = new List<string>();

            if (!_controlFaltante)
            {
                var stored = _dal.GetStoredDVForTable(tableName);

                if (stored == null)
                {
                    // Borraron la fila de control de esta tabla
                    if (filas.Any()) _controlProblemas.Add(tableName);
                }
                else if (stored.Registros == null)
                {
                    // No se pudo descifrar: alteraron el control
                    _controlProblemas.Add(tableName);
                }
                else
                {
                    var nuevos = actuales.Except(stored.Registros).ToList();
                    var faltantes = stored.Registros.Except(actuales).ToList();
                    var dvhs = filas.Select(f => f.Last().Trim()).Where(d => d != ceros).ToList();
                    bool dvvOk = CalcularDVV(dvhs) == stored.DVV.Trim();
                    bool datosIntactos = dvvOk && !agregados.Any() && !modificados.Any();

                    if (datosIntactos)
                    {
                        // Los datos están bien: si la lista no coincide, alteraron el control
                        if (nuevos.Any() || faltantes.Any())
                            _controlProblemas.Add(tableName);
                    }
                    else
                    {
                        agregados = agregados.Union(nuevos).ToList();
                        modificados = modificados.Except(agregados).ToList();
                        eliminados = faltantes;

                        if (!dvvOk && !agregados.Any() && !modificados.Any() && !eliminados.Any())
                            _controlProblemas.Add(tableName);
                    }
                }
            }

            var dic = new Dictionary<string, List<string>>();
            if (agregados.Any()) dic["Add"] = agregados;
            if (modificados.Any()) dic["Update"] = modificados;
            if (eliminados.Any()) dic["Delete"] = eliminados;

            if (dic.Any())
                Inconsistencias[tableName] = dic;
        }


        public bool HayInconsistencias()
        {
            if (!VerificarBaseDatosExiste())
                return true;

            VerificarTodo();
            return Inconsistencias.Any();
        }

        [DebuggerStepThrough]
        public void VerifyDV(bool isEmergencyUser, string username)
        {
            BaseDatosEliminada = false;

            // 1. Verificar primero si la base de datos existe
            if (!VerificarBaseDatosExiste())
            {
                Inconsistencias = new Dictionary<string, Dictionary<string, List<string>>>();

                if (isEmergencyUser)
                    throw new DVException(DVErrorType.EmergencyUser);

                throw new DVException(DVErrorType.NoEmergencyUser);
            }

            // 2. Si existe, verificar tablas y tabla de control
            VerificarTodo();

            if (Inconsistencias.Any())
            {
                if (isEmergencyUser)
                    throw new DVException(DVErrorType.EmergencyUser);

                throw new DVException(DVErrorType.NoEmergencyUser);
            }
        }

        /*
        [DebuggerStepThrough]
        public void VerifyDV(bool isEmergencyUser, string username)
        {
            Inconsistencias = new Dictionary<string, Dictionary<string, List<string>>>();
            BaseDatosEliminada = false;

            // 1. Verificar primero si la base de datos existe
            if (!VerificarBaseDatosExiste())
            {
                if (isEmergencyUser)
                    throw new DVException(DVErrorType.EmergencyUser);

                throw new DVException(DVErrorType.NoEmergencyUser);
            }

            // 2. Si existe, verificar tablas y DVs normalmente
            foreach (var tabla in _dal.GetTableNames())
            {
                VerificarInconsistencias(tabla);
            }

            if (Inconsistencias.Any())
            {
                UsuarioBLL userBLL = new UsuarioBLL();

                if (isEmergencyUser)
                {

                    throw new DVException(DVErrorType.EmergencyUser);
                }

                throw new DVException(DVErrorType.NoEmergencyUser);
            }
        }
        public bool HayInconsistencias()
        {
            Inconsistencias = new Dictionary<string, Dictionary<string, List<string>>>();
            foreach (var tabla in _dal.GetTableNames())
            {
                VerificarInconsistencias(tabla);
            }

            if (Inconsistencias.Any())
            {
                return true;
            }
            return false;
        }
        public void VerificarInconsistencias(string tableName)
        {
            List<string> dvhsActuales = _dal.GetDVHsFromTable(tableName); //dvhs de la tabla tableName
            int cantidadActual = dvhsActuales.Count; //cantidad de registros actuales de la tabla tableName

            string dvvActual = CalcularDVV(dvhsActuales);

            DigitoVerificadorBE storedDV = _dal.GetStoredDVForTable(tableName); //registro de la tabla DigitosVerificadores de la tableName. Devuelve el campo dvv y cantidadRegistros esperada
            int cantidadEsperada = storedDV != null ? storedDV.CantidadRegistros : 0;
            
            var registrosActuales = _dal.GetTableData(tableName); //registros actuales de la tabla tableName

            bool hayInconsistencia = false; 
            var dic = new Dictionary<string, List<string>>();

            // Verificar agregados (por defecto DVH = '000...')
            var agregados = registrosActuales
                .Where(r => r.Last() == new string('0', 64))
                .Select(r => r[0])
                .ToList();

            if (agregados.Any())
            {
                dic["Add"] = agregados;
                hayInconsistencia = true;
            }

            var cantidadReal = cantidadActual - agregados.Count; //cantidadAntesDeAgregar, si es que se agregaron registros
            // Verificar eliminados
            if (cantidadReal < cantidadEsperada)
            {
                dic["Delete"] = new List<string> { (cantidadEsperada - cantidadReal).ToString() };
                hayInconsistencia = true;
            }

            // Verificar modificados
            var modificados = new List<string>(); 
            foreach (var fila in registrosActuales)
            {
                string id = fila[0];
                string dvhAlmacenado = fila.Last();
                string dvhCalculado = CalcularDVH(fila);

                if (dvhAlmacenado != dvhCalculado)
                {
                    if (!agregados.Contains(id))  // Ignorar si está recién agregado
                    {
                        modificados.Add(id);
                        hayInconsistencia = true;
                    }
                }
            }

            if (modificados.Any())
                dic["Update"] = modificados;

            // Guardar solo si hubo inconsistencias
            if (hayInconsistencia)
                Inconsistencias[tableName] = dic;
        }*/
    }
}
