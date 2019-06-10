using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace EncryptionManager
{
    public class LongKeyValuePairGenerator
    {
        public KeyValuePair<string, string> GetLongKeyAndIV(int bitLength)
        {
            RNGCryptoServiceProvider rngProvider = new RNGCryptoServiceProvider();
            byte[] key = new byte[bitLength / 8];
            byte[] iv = new byte[bitLength / 8];
            rngProvider.GetBytes(key);
            rngProvider.GetBytes(iv);

            return new KeyValuePair<string, string>(Convert.ToBase64String(key), Convert.ToBase64String(iv));
        }

    }
}
