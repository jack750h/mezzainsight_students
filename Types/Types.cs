using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Types
{
    public class ParmStruct
    {
        public string Name { get; set; }
        public SqlDbType DataType { get; set; }
        public int Size { get; set; }
        public object Value { get; set; }
        public ParameterDirection Direction { get; set; }

        public ParmStruct(string name, SqlDbType type, int size, object value, ParameterDirection direction)
        {
            Name = name;
            DataType = type;
            Size = size;
            Value = value;
            Direction = direction;
        }
    }

    public enum ErrorType
    {
        Model,
        Business,
        System
    }
}
