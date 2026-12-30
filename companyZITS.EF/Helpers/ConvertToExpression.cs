using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.EF.Helpers
{
    public static class ConvertToExpression
    {
        public static Expression<Func<T, object>> Lambda<T>(string memberName)
        {
            var parameterExpression = Expression.Parameter(typeof(T), "x");
            var memberExpression = Expression.PropertyOrField(parameterExpression, memberName);
            var unaryExpression = Expression.Convert(memberExpression, typeof(object));
            var result = (Expression<Func<T, object>>)Expression.Lambda(unaryExpression, parameterExpression);
            return result;
        }
    }
}
