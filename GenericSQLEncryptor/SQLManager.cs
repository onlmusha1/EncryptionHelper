using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericSQLEncryptor
{
    public class SQLManager : IDesignTimeDbContextFactory<GenericDBContext>
    {
        private readonly string ConnectionString;
        private readonly string MigrationsTable;
        private readonly string SchemaName;
        
        public SQLManager(string connectionString, string migrationsTable, string schemaName)
        {
            this.ConnectionString = connectionString;
            this.MigrationsTable = migrationsTable;
            this.SchemaName = schemaName;
        }

        public GenericDBContext CreateDbContext(string[] args)
        {
            return new GenericDBContext(this.ConnectionString, this.MigrationsTable, this.SchemaName);
        }
    }
}
