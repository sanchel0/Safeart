using BE;
using DAL;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BackupRestoreBLL
    {
        private BackupRestoreDAL backupRestoreDAL;

        public BackupRestoreBLL()
        {
            backupRestoreDAL = new BackupRestoreDAL();
        }

        public void Backup(string path)
        {
            backupRestoreDAL.Backup(path);
            EventoBLL.Insert(Operacion.Backup);
        }

        public void Restore(string path)
        {
            backupRestoreDAL.Restore(path);
            EventoBLL.Insert(Operacion.Restore);
        }

        public void RestoreReparacion(string path)
        {
            backupRestoreDAL.Restore(path);
        }
    }
}
