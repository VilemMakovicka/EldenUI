using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EldenUI {
    public class AssetEntry<T> {
        private T m_value;
        public T Value {
            get {
                return m_value;
            }
        }

        public AssetEntry(T value){
            m_value = value;
        }
    }
}
