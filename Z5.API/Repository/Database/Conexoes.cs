namespace Z5.API.Repository.Database
{
    public interface IProducaoDapper : IDapper
    {
    }

    public interface IBackupDapper : IDapper
    {
    }

    public class ProducaoDapper : DapperDatabase, IProducaoDapper
    {
        public ProducaoDapper(
            string strProv,
            string strConn)
            : base(strProv, strConn)
        {
        }
    }

    public class BackupDapper : DapperDatabase, IBackupDapper
    {
        public BackupDapper(
            string strProv,
            string strConn)
            : base(strProv, strConn)
        {
        }
    }
}