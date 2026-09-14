using System;
using System.Collections.Generic;
using System.Reflection;

namespace EldenUI.Events {
    public class Event {
        private Action eventAction;

        /// <summary>
        /// Tries to invoke all methods registered to this event.
        /// </summary>
        public void Trigger() {
            eventAction?.Invoke();
        }

        /// <summary>
        /// Registers one method to this event.
        /// </summary>
        /// <param name="method"></param>
        public void RegisterMethod(Action method) {
            eventAction += method;
        }

        /// <summary>
        /// Registers multiple methods to this event.
        /// </summary>
        /// <param name="methods"></param>
        public void RegisterMethods(List<Action> methods) {
            foreach(var method in methods) {
                RegisterMethod(method);
            }
        }

        /// <summary>
        /// Registers multiple methods to this event.
        /// </summary>
        /// <param name="methods"></param>
        public void RegisterMethods(List<MethodInfo> methods) {
            foreach(var method in methods) {
                RegisterMethod((Action)Delegate.CreateDelegate(typeof(Action), method));
            }
        }
    }

    public class Event<T> {
        private Action<T> eventAction;

        /// <summary>
        /// Tries to invoke all methods registered to this event.
        /// </summary>
        public void Trigger(T parameters) {
            eventAction?.Invoke(parameters);
        }

        /// <summary>
        /// Registers one method to this event.
        /// </summary>
        /// <param name="method"></param>
        public void RegisterMethod(Action<T> method) {
            eventAction += method;
        }

        /// <summary>
        /// Registers multiple methods to this event.
        /// </summary>
        /// <param name="methods"></param>
        public void RegisterMethods(List<Action<T>> methods) {
            methods.ForEach((method) => {
                RegisterMethod(method);
            });
        }

        /// <summary>
        /// Registers multiple methods to this event.
        /// </summary>
        /// <param name="methods"></param>
        public void RegisterMethods(List<MethodInfo> methods) {
            List<Action<T>> actionList = methods.ConvertAll(methodInfo => (Action<T>)Delegate.CreateDelegate(typeof(Action<T>), methodInfo));
            RegisterMethods(actionList);
        }
    }
}
