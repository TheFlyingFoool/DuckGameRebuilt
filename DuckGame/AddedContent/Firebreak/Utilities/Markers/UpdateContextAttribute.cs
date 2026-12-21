using System;
using System.Collections.Generic;
using System.Reflection;

namespace AddedContent.Firebreak
{
    public static partial class Marker
    {
        [AttributeUsage(AttributeTargets.Method)]
        public class UpdateContextAttribute : MarkerAttribute
        {
            public static List<UpdateContextAttribute> All = new();

            private Action _invoke;

            private Action GetInvoke()
            {
                if (_invoke == null)
                {
                    MethodInfo method = (MethodInfo)Member;
                    _invoke = method.ReturnType == typeof(void)
                        ? (Action)Delegate.CreateDelegate(typeof(Action), method)
                        : () => method.Invoke(null, null);
                }
                return _invoke;
            }

            public void Invoke() => GetInvoke()();

            protected override void Implement()
            {
                GetInvoke();
                All.Add(this);
            }
        }
    }
}