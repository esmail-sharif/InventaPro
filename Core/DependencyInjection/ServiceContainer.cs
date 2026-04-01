using System;
using System.Collections.Generic;

namespace InventaPro.Core.DependencyInjection
{
    /// <summary>
    /// حاوية الخدمات لإدارة Dependency Injection
    /// </summary>
    public class ServiceContainer
    {
        private static readonly Dictionary<Type, Type> services = new Dictionary<Type, Type>();
        private static readonly Dictionary<Type, object> singletons = new Dictionary<Type, object>();
        private static readonly Dictionary<Type, object> instances = new Dictionary<Type, object>();
        private static readonly object lockObject = new object();

        /// <summary>
        /// تسجيل خدمة جديدة
        /// </summary>
        public static void Register<TInterface, TImplementation>()
            where TImplementation : TInterface
        {
            lock (lockObject)
            {
                services[typeof(TInterface)] = typeof(TImplementation);
            }
        }

        /// <summary>
        /// تسجيل خدمة كـ Singleton (يُنشأ عند أول Resolve)
        /// </summary>
        public static void RegisterSingleton<TInterface, TImplementation>()
            where TImplementation : TInterface
        {
            lock (lockObject)
            {
                services[typeof(TInterface)] = typeof(TImplementation);
            }
        }

        /// <summary>
        /// تسجيل instance جاهز (للاستخدام مع BLL التي تحتاج حقن DAL)
        /// </summary>
        public static void RegisterInstance<T>(T instance)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));
            lock (lockObject)
            {
                instances[typeof(T)] = instance;
            }
        }

        /// <summary>
        /// الحصول على instance من الخدمة
        /// </summary>
        public static T Resolve<T>()
        {
            return (T)Resolve(typeof(T));
        }

        /// <summary>
        /// الحصول على instance من الخدمة حسب النوع
        /// </summary>
        public static object Resolve(Type type)
        {
            lock (lockObject)
            {
                if (instances.ContainsKey(type))
                    return instances[type];
                if (singletons.ContainsKey(type))
                    return singletons[type];
                if (!services.ContainsKey(type))
                    throw new InvalidOperationException(
                        $"الخدمة {type.Name} غير مسجلة. استخدم ServiceContainer.Register أو RegisterInstance أولاً.");
                Type implementationType = services[type];
                object instance = Activator.CreateInstance(implementationType);
                singletons[type] = instance;
                return instance;
            }
        }

        /// <summary>
        /// مسح جميع التسجيلات
        /// </summary>
        public static void Clear()
        {
            lock (lockObject)
            {
                services.Clear();
                singletons.Clear();
                instances.Clear();
            }
        }

        /// <summary>
        /// التحقق من تسجيل خدمة
        /// </summary>
        public static bool IsRegistered<T>()
        {
            lock (lockObject)
            {
                return services.ContainsKey(typeof(T)) || instances.ContainsKey(typeof(T));
            }
        }
    }
}
