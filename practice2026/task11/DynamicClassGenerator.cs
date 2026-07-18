using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using Microsoft.CSharp;

namespace task11
{
    public static class DynamicClassGenerator
    {
        public static object CreateCalculator()
        {
            string classCode = @"
using System;

public class Calculator
{
    public int Add(int a, int b) => a + b;
    public int Minus(int a, int b) => a - b;
    public int Mul(int a, int b) => a * b;
    public int Div(int a, int b) => a / b;
}";

            var provider = new CSharpCodeProvider();
            var options = new CompilerParameters
            {
                GenerateExecutable = false,
                GenerateInMemory = true
            };
            options.ReferencedAssemblies.Add("System.dll");

            var result = provider.CompileAssemblyFromSource(options, classCode);

            if (result.Errors.Count > 0)
            {
                string errors = "";
                foreach (CompilerError error in result.Errors)
                {
                    errors += error.ErrorText + "\n";
                }
                throw new Exception("Ошибка компиляции:\n" + errors);
            }

            var type = result.CompiledAssembly.GetType("Calculator");
            return Activator.CreateInstance(type);
        }
    }
}
