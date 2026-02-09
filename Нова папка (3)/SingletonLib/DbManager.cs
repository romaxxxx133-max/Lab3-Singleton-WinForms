namespace SingletonLib
{
    public sealed class DbManager
    {
        private static DbManager _instance;
        private static readonly object _lock = new object();

        public static DbManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new DbManager();

                    return _instance;
                }
            }
        }


        public string ConnectionString { get; private set; }

        private DbManager()
        {
            ConnectionString = "Server=localhost;Database=Demo;Trusted_Connection=True;";
        }

        public string Query(string sql)
        {
            Logger.Instance.Log("DB QUERY: " + sql);
            return "Result for: " + sql;
        }
    }
}
