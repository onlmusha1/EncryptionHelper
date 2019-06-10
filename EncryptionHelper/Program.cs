using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EncryptionManager;
using System.Security.Cryptography;

namespace EncryptionHelper
{
    class Program
    {
        static void Main(string[] args)
        {
            LongKeyValuePairGenerator pairGenerator = new LongKeyValuePairGenerator();
            KeyValuePair<string, string> keyAndIV = pairGenerator.GetLongKeyAndIV(2048);

            List<EncryptionService> services = new List<EncryptionService>()
            {
                new EncryptionService(keyAndIV.Key, keyAndIV.Value, ValidBlockSizes.bit256),
                new EncryptionService(keyAndIV.Key, keyAndIV.Value, ValidBlockSizes.bit128, PaddingMode.PKCS7, CipherMode.CBC, SymmetricAlgorithmEncryptionTypes.AES),
                new EncryptionService(keyAndIV.Key, keyAndIV.Value, ValidBlockSizes.bit64, PaddingMode.PKCS7, CipherMode.CBC, SymmetricAlgorithmEncryptionTypes.DES),
                new EncryptionService(keyAndIV.Key, keyAndIV.Value, ValidBlockSizes.bit64, PaddingMode.PKCS7, CipherMode.CBC, SymmetricAlgorithmEncryptionTypes.RC2),
                new EncryptionService(keyAndIV.Key, keyAndIV.Value, ValidBlockSizes.bit64, PaddingMode.PKCS7, CipherMode.CBC, SymmetricAlgorithmEncryptionTypes.TripleDES)
            };
            
            TestObj test = new TestObj();
            test.InitalizeInts();
            string testString = "This is a test string for every encryption type";
            
            foreach(EncryptionService service in services)
            {
                Console.WriteLine($"Beginning test for {service.Type}\n\n");
                Console.WriteLine($"Orignal Message : {testString}");
                string encryptedString = service.EncryptData(testString);
                Console.WriteLine($"Encrypted Message: {encryptedString}");
                string decryptedString = service.DecryptData(encryptedString);
                Console.WriteLine($"Decrypted Message: {decryptedString}");
                Console.WriteLine("Beginning test for serializing and deserialing encrypted objects.");
                Console.WriteLine($"Orginal intergers in object : {GetStringFromObject(test)}");
                string encryptedObj = service.EncryptObj(test);
                Console.WriteLine($"Encrypted object string: {encryptedObj}");
                TestObj decryptedObj = service.DecryptObj<TestObj>(encryptedObj);
                Console.WriteLine($"Decrypted intergers in decrypted object : {GetStringFromObject(decryptedObj)}");
            }
        }

        static string GetStringFromObject(TestObj obj)
        {
            string retVal = "";
            foreach(int i in obj.ints)
            {
                retVal += $" {i}";
            }
            return retVal;
        }
    }
}
