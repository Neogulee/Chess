using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;


namespace Board
{
    public static class ComponentHandlerRegister
    {
        public static void register(SystemManager system_manager)
        {
            EntitySystem entity_system = system_manager.get_system<EntitySystem>();

            var types = Assembly.GetAssembly(typeof(IComponentHandler)).GetTypes()
                                .Where(type => !type.IsInterface &&
                                               !type.IsAbstract);

            foreach (Type type in types)
            {
                var arguments = type.GetInterfaces().FirstOrDefault(
                    x => x.IsGenericType &&
                    x.GetGenericTypeDefinition() == typeof(IComponentHandler<,>)
                )?.GetGenericArguments();

                if (arguments is null || arguments.Length < 2)
                    continue;
                    
                Type system_type = arguments[0];
                Type component_type = arguments[1];

                if (Activator.CreateInstance(type) is not IComponentHandler handler)
                    continue;

                handler.bind(system_manager.get_system(system_type));
                entity_system.register_handler(component_type, handler);
            }
        }
    }
}