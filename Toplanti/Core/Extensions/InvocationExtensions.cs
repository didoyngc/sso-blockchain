using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Logging;
using Core.Utilities.Results;

namespace Core.Extensions
{
    public static class InvocationExtensions
    {
        public static string GetArgumentValue(this IInvocation invocation, string argumentName)
        {
            if (argumentName == ":result")
                return $"Veriler= {invocation.GetReturnValueText()}";
            var writeAllArguments = argumentName == ":datas";
            var parameters = invocation.GetConcreteMethod().GetParameters();
            var value = "";
            for (var i = 0; i < invocation.Arguments.Length; i++)
            {
                var _argumentName = parameters[i].Name;
                if (_argumentName == argumentName || writeAllArguments)
                    value +=
                        $"{(writeAllArguments ? $"{_argumentName}: " : "")}{invocation.Arguments[i]}"; //argüman noktalı gelebilir veya alt öğeleri olabilir
                else value += $"{argumentName}: -Değişken Yok-";
            }
            return value;
        }

        public static string GetReturnValueText(this IInvocation invocation)
        {
            return invocation.ReturnValue.GetType().GetInterfaces().Contains(typeof(IResult)) ? ((Result)invocation.ReturnValue).Message : $"{invocation.ReturnValue}";
        }
    }
}
