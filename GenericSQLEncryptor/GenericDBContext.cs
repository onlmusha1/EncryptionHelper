using System;
using System.Collections.Generic;
using System.Linq;
using EncryptionManager;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Collections;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Data.Entity.Infrastructure;

namespace GenericSQLEncryptor
{
    public class GenericDBContext : DbContext
    {
        private readonly string ConnectionString;
        private readonly string MigrationsTable;
        private readonly string Schema;
        private readonly GenericTypedDictionary<string, object> _Dict = new GenericTypedDictionary<string, object>(null);

        private List<EntityEntry> entries = new List<EntityEntry>();
        
        public GenericDBContext(string connectionString, string migrationsTable, string schema)
        {
            this.ConnectionString = connectionString;
            this.MigrationsTable = migrationsTable;
            this.Schema = schema;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(ConnectionString, x => x.MigrationsHistoryTable(this.MigrationsTable, this.Schema));
            if (!base.Database.CanConnect())
            {
                throw new ApplicationException("Could not connect to the database!");
            }
        }

        private void UpdateAuditEntries()
        {
            var newEntires = ChangeTracker.Entries().Where(e => e.State == EntityState.Added);
            if (newEntires.Any())
            {
                foreach(var entry in newEntires)
                {
                    //Nothing new should be added. Only changed.
                    entry.CurrentValues.SetValues(entry.OriginalValues);
                }
            }
        }

        public void TryEncryptColumns(string Key, string IV, ValidBlockSizes size = ValidBlockSizes.bit256, PaddingMode padding = PaddingMode.PKCS7, CipherMode cipher = CipherMode.CBC, SymmetricAlgorithmEncryptionTypes type = SymmetricAlgorithmEncryptionTypes.Rijndael)
        {
            EncryptionService encrypt = new EncryptionService(Key, IV, size, padding, cipher, type);
            foreach(var dbSet in this._Dict)
            {
                var allEntities = dbSet.Select(a => a).ToList();
                for (int i = 0; i < allEntities.Count; i++)
                {
                    allEntities[i] = encrypt.EncryptObj(allEntities[i]);
                }
            }
        }

        public void TryDecryptColumns(string Key, string IV, ValidBlockSizes size = ValidBlockSizes.bit256, PaddingMode padding = PaddingMode.PKCS7, CipherMode cipher = CipherMode.CBC, SymmetricAlgorithmEncryptionTypes type = SymmetricAlgorithmEncryptionTypes.Rijndael)
        {
            EncryptionService decrypt = new EncryptionService(Key, IV, size, padding, cipher, type);
            
            foreach(var dbSet in this._Dict)
            {
                var allEntities = dbSet.Select(a => a).ToList();
                for (int i = 0; i < allEntities.Count; i++)
                {
                    if(allEntities[i] is string encryptedValue)
                    {
                        var entityType = allEntities[i].GetType();
                        var className = entityType.Name;
                        //Needs to be more generic: allEntities[i] = decrypt.DecryptObj<>((string)allEntities[i], className);
                    }
                    
                }

            }
        }

        public override int SaveChanges()
        {
            this.UpdateAuditEntries();
            return base.SaveChanges();
        }
        public int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            this.UpdateAuditEntries();
            return base.SaveChanges();
        }
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            this.UpdateAuditEntries();
            return base.SaveChangesAsync(cancellationToken);
        }
        public void AddDbSets<T>(List<T> classes)
            where T : DbEntityEntry
            => classes.ForEach(x => this.AddDbSet(x));

        public void AddDbSet<T>(T classToEncrypt)
            where T : DbEntityEntry
        {
            DbSet<T> specificSet = base.Set<T>();
            //this.entries.Add(specificSet);
        }
    }

    internal class GenericTypedList<TValue> : IEnumerable<DbSet<TValue>>
        where TValue : class
    {
        private List<DbSet<TValue>> _list = new List<DbSet<TValue>>();
        private DbContext _context;

        public GenericTypedList(DbContext context)
        {
            _context = context;
        }

        public void Add(TValue value)
        {
            this._list.Add(_context.Set<TValue>());
        }

        public DbSet<TValue> TryGetValue(TValue value)
        {
            foreach(var listItem in this._list)
            {
                if(listItem.First().GetType().Equals(value))
                {
                    return listItem;
                }
            }
            return default;
        }

        public IEnumerator<DbSet<TValue>> GetEnumerator()
        {
            foreach(var value in this._list)
            {
                yield return value;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
            => this.GetEnumerator();
    }

    internal class GenericTypedDictionary<TKey, TValue> : IEnumerable<DbSet<TValue>>
        where TValue : class
    {
        private Dictionary<TKey, DbSet<TValue>> _dictionary = new Dictionary<TKey, DbSet<TValue>>();
        private DbContext context;
        public GenericTypedDictionary(DbContext context)
        {
            this.context = context;
        }

        public void Add(TKey key, TValue value)
        {
            if(!_dictionary.ContainsKey(key))
            {
                _dictionary.Add(key, context.Set<TValue>());
            }
            else { throw new ArgumentException("Dictionary already contains key!"); }
        }      
        public bool TryGetValue(TKey key, out DbSet<TValue> value)
        {
            bool couldGet = this._dictionary.TryGetValue(key, out value);
            if (couldGet) { return true; }
            else return false;
        }

        public bool Contains(TKey key)
        {
            if (_dictionary.ContainsKey(key)) { return true; } else { return false; }
        }

        public IEnumerator<DbSet<TValue>> GetEnumerator()
        {
            foreach(KeyValuePair<TKey, DbSet<TValue>> val in _dictionary)
            {
                yield return val.Value;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
            => this.GetEnumerator();
    }
}
