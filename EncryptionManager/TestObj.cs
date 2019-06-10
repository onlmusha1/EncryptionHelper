using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace EncryptionManager
{
    [Serializable()]
    public class TestObj : IEncryptable
    {
        public List<int> ints = new List<int>(100);

        public TestObj() { }
        public TestObj(SerializationInfo info, StreamingContext context)
        {
            ints = (List<int>) info.GetValue("ints", typeof(List<int>));
        }

        public void InitalizeInts()
        {
            Random rnd = new Random();
            for (int i = 0; i < ints.Capacity; i++)
            {
                ints.Add(rnd.Next(0, int.MaxValue));
            }
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("ints", ints, typeof(List<int>));
        }
    }
}
