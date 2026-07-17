using System;

namespace Task05
{
    public class TestClass
    {
        public int PublicField;
        private string _privateField;
        public int Property { get; set; }
        private int PrivateProperty { get; set; }

        public void Method() { }
        public int MethodWithParams(string name, int age) { return 0; }
        private void PrivateMethod() { }
        public static void StaticMethod() { }
    }

    [Serializable]
    public class AttributedClass { }

    [Obsolete]
    public class ObsoleteClass { }
}
