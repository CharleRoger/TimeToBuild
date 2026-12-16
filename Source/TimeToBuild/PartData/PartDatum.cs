using System.Collections.Generic;

namespace TimeToBuild.PartData
{
    public class PartDatum
    {
        public struct Definition
        {
            public string NodeName;
            public List<string> IntKeys;
            public List<string> DoubleKeys;
            public List<string> StringKeys;
        }

        public struct ParameterStruct
        {
            public Dictionary<string, int> Ints;
            public Dictionary<string, double> Doubles;
            public Dictionary<string, string> Strings;
        }

        public string Name { get; private set; }
        public uint ID { get; private set; }
        private ParameterStruct Parameters = new ParameterStruct();

        public ConfigNode Save()
        {
            var node = new ConfigNode();

            node.AddValue("Name", Name);
            node.AddValue("ID", ID);
            foreach (var parameter in Parameters.Ints)
            {
                node.AddValue(parameter.Key, parameter.Value);
            }
            foreach (var parameter in Parameters.Doubles)
            {
                node.AddValue(parameter.Key, parameter.Value);
            }
            return node;
        }

        public PartDatum(string name, uint id, ParameterStruct parameters)
        {
            Name = name;
            ID = id;
            Parameters = parameters;
        }

        public PartDatum(ConfigNode node, Definition definition)
        {
            if (node.HasValue("Name")) Name = node.GetValue("Name");
            if (node.HasValue("ID")) ID = uint.Parse(node.GetValue("ID"));

            Parameters.Ints = new Dictionary<string, int>();
            foreach (var key in definition.IntKeys)
            {
                if (node.HasValue(key)) Parameters.Ints[key] = int.Parse(node.GetValue(key));
            }

            Parameters.Doubles = new Dictionary<string, double>();
            foreach (var key in definition.DoubleKeys)
            {
                if (node.HasValue(key)) Parameters.Doubles[key] = double.Parse(node.GetValue(key));
            }

            Parameters.Strings = new Dictionary<string, string>();
            foreach (var key in definition.StringKeys)
            {
                if (node.HasValue(key)) Parameters.Strings[key] = node.GetValue(key);
            }
        }

        public int GetInt(string key)
        {
            if (Parameters.Ints.ContainsKey(key)) return Parameters.Ints[key];
            return 0;
        }

        public void SetInt(string key, int value)
        {
            Parameters.Ints[key] = value;
        }

        public double GetDouble(string key)
        {
            if (Parameters.Doubles.ContainsKey(key)) return Parameters.Doubles[key];
            return 0;
        }

        public void SetDouble(string key, double value)
        {
            Parameters.Doubles[key] = value;
        }

        public string GetString(string key)
        {
            if (Parameters.Strings.ContainsKey(key)) return Parameters.Strings[key];
            return "";
        }

        public void SetString(string key, string value)
        {
            Parameters.Strings[key] = value;
        }
    }
}
