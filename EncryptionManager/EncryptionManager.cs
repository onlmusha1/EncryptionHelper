using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization.Formatters.Binary;

namespace EncryptionManager
{
    public enum SymmetricAlgorithmEncryptionTypes
    {
        AES = 0,
        DES = 1,
        RC2 = 2,
        Rijndael = 3,
        TripleDES = 4
    }
    public enum ValidBlockSizes
    {
        bit64 = 64,
        bit128 = 128,
        bit192 = 192,
        bit256 = 256

    }
    public class EncryptionService
    {
        private readonly byte[] Key;
        private readonly byte[] IV;
        private readonly int BlockSize;
        private readonly PaddingMode Padding;
        private readonly CipherMode Cipher;
        public SymmetricAlgorithmEncryptionTypes Type { get; }


        #region CTOR
        public EncryptionService(string Key, string IV, ValidBlockSizes size, PaddingMode padding = PaddingMode.PKCS7, CipherMode mode = CipherMode.CBC, SymmetricAlgorithmEncryptionTypes type = SymmetricAlgorithmEncryptionTypes.Rijndael)
        {
            this.Key = Convert.FromBase64String(Key);
            this.IV = Convert.FromBase64String(IV);
            this.CheckBlockSize(type, size);
            this.BlockSize = (int)size;
            this.Padding = padding;
            this.Cipher = mode;
            this.Type = type;
        }
        public EncryptionService(byte[] Key, byte[] IV, ValidBlockSizes size, PaddingMode padding = PaddingMode.PKCS7, CipherMode mode = CipherMode.CBC, SymmetricAlgorithmEncryptionTypes type = SymmetricAlgorithmEncryptionTypes.Rijndael)
        {
            this.Key = Key;
            this.IV = IV;
            this.CheckBlockSize(type, size);
            this.BlockSize = (int)size;
            this.Padding = padding;
            this.Cipher = mode;
            this.Type = type;
        }

        private byte[] GetBytes(string str)
        {
            return Encoding.Default.GetBytes(str);
        }
        private string GetString(byte[] bytes)
        {
            return Encoding.Default.GetString(bytes);
        }

        private void CheckBlockSize(SymmetricAlgorithmEncryptionTypes type, ValidBlockSizes size)
        {
            ValidBlockSizes[] aesBlocks = new ValidBlockSizes[] { ValidBlockSizes.bit128 };
            ValidBlockSizes[] desBlocks = new ValidBlockSizes[] { ValidBlockSizes.bit64 };
            ValidBlockSizes[] rc2Blocks = new ValidBlockSizes[] { ValidBlockSizes.bit64 };
            ValidBlockSizes[] tripleDESBlocks = new ValidBlockSizes[] { ValidBlockSizes.bit64 };
            ValidBlockSizes[] rijandaelBlocks = new ValidBlockSizes[] { ValidBlockSizes.bit128, ValidBlockSizes.bit64, ValidBlockSizes.bit256 };

            if (type == SymmetricAlgorithmEncryptionTypes.AES) { if (!aesBlocks.Contains(size)) { throw new ArgumentException("AES can only use 128 bit encryption!"); } }
            if (type == SymmetricAlgorithmEncryptionTypes.DES) { if (!desBlocks.Contains(size)) { throw new ArgumentException("DES can only use 64 bit encryption!"); } }
            if (type == SymmetricAlgorithmEncryptionTypes.RC2) { if (!rc2Blocks.Contains(size)) { throw new ArgumentException("RC2 can only use 64 bit encryption!"); } }
            if (type == SymmetricAlgorithmEncryptionTypes.TripleDES) { if (!tripleDESBlocks.Contains(size)) { throw new ArgumentException("Triple DES can only use 128 bit or 192 bit encryption!"); } }
            if (type == SymmetricAlgorithmEncryptionTypes.Rijndael) { if (!rijandaelBlocks.Contains(size)) { throw new ArgumentException("Rijndael AES can only use 128, 192, or 256 bit encryption!"); } }

        }

        #endregion

        public string EncryptData(string plainData)
            => this.GetString(this.EncryptDataFromStringToBytes(this.GetBytes(plainData)));
        public string EncryptData(byte[] plainData)
            => this.GetString(this.EncryptDataFromStringToBytes(plainData));

        public string EncryptObj<T>(T objectToEncrypt)
        {
            byte[] serializedObj = this.SerializeObj(objectToEncrypt);
            return this.EncryptData(serializedObj);
        }

        private byte[] EncryptDataFromStringToBytes(byte[] plainData)
        {
            if (plainData.Length <= 0 || !plainData.Any())
                throw new ArgumentNullException("plainData");
            byte[] encryptedBytes = default;
            using (SymmetricAlgorithm alg = this.GetAlgorithm())
            {
                alg.BlockSize = this.BlockSize;
                alg.Mode = this.Cipher;
                alg.Padding = this.Padding;
                var key = new Rfc2898DeriveBytes(this.Key, this.IV, 1000);
                alg.Key = key.GetBytes(alg.KeySize / 8);
                alg.IV = key.GetBytes(alg.BlockSize / 8);
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, alg.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        using (BinaryWriter bwEncrypt = new BinaryWriter(csEncrypt))
                        {
                            bwEncrypt.Write(plainData, 0, plainData.Length);
                        }
                    }
                    encryptedBytes = msEncrypt.ToArray();
                }
            }
            return encryptedBytes;
        }

        private byte[] SerializeObj<T>(T objToSerialize)
        {
            BinaryFormatter b = new BinaryFormatter();
            byte[] retVal = default;
            using (MemoryStream msSerialize = new MemoryStream())
            {
                b.Serialize(msSerialize, objToSerialize);
                retVal = msSerialize.ToArray();
            }
            return retVal;
        }
        private T DeserializeObj<T>(byte[] bytesToDeserialize, T className)
            where T: class
        {
            BinaryFormatter b = new BinaryFormatter();
            T retVal = default;
            using (MemoryStream msDeSerialize = new MemoryStream())
            {
                msDeSerialize.Write(bytesToDeserialize, 0, bytesToDeserialize.Length);
                msDeSerialize.Seek(0, SeekOrigin.Begin);
                retVal = (T)b.Deserialize(msDeSerialize);
            }
            return retVal;
        }

        public string DecryptData(string encryptedData)
            => this.GetString(this.DecryptDataFromByteArray(this.GetBytes(encryptedData)));
        public string DecryptData(byte[] encryptedData)
            => this.GetString(this.DecryptDataFromByteArray(encryptedData));

        public T DecryptObj<T>(string encryptedData, T className)
            where T: class
        {
            byte[] decryptedObj = this.DecryptDataFromByteArray(this.GetBytes(encryptedData));
            return this.DeserializeObj<T>(decryptedObj);
        }

        private byte[] DecryptDataFromByteArray(byte[] encryptedData)
        {
            if (encryptedData.Length <= 0 || !encryptedData.Any())
                throw new ArgumentNullException("encryptedData");
            byte[] decryptedBytes = default;
            using (SymmetricAlgorithm alg = this.GetAlgorithm())
            {
                alg.BlockSize = this.BlockSize;
                alg.Mode = this.Cipher;
                alg.Padding = this.Padding;
                var key = new Rfc2898DeriveBytes(this.Key, this.IV, 1000);
                alg.Key = key.GetBytes(alg.KeySize / 8);
                alg.IV = key.GetBytes(alg.BlockSize / 8);
                using (MemoryStream msDecrypt = new MemoryStream(encryptedData))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, alg.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        using (BinaryReader brDecrypt = new BinaryReader(csDecrypt))
                        {
                            decryptedBytes = brDecrypt.ReadBytes(encryptedData.Length);
                        }
                    }
                }
            }
            return decryptedBytes;
        }

        private SymmetricAlgorithm GetAlgorithm()
        {
            switch (Type)
            {
                case SymmetricAlgorithmEncryptionTypes.AES: return new AesManaged();
                case SymmetricAlgorithmEncryptionTypes.DES: return new DESCryptoServiceProvider();
                case SymmetricAlgorithmEncryptionTypes.RC2: return new RC2CryptoServiceProvider();
                case SymmetricAlgorithmEncryptionTypes.Rijndael: return new RijndaelManaged();
                case SymmetricAlgorithmEncryptionTypes.TripleDES: return new TripleDESCryptoServiceProvider();
                default: throw new InvalidOperationException($"Could not return a valid algorithm for type {Type}");
            }
        }

    }
}
