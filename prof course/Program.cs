using System;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace SerializationHomework
{
    // Сериализуемый класс
    public class F
    {
        public int i1, i2, i3, i4, i5;

        public static F Get() => new F { i1 = 1, i2 = 2, i3 = 3, i4 = 4, i5 = 5 };
    }

    class Program
    {
        
        public static string MySerialize(object obj)
        {
            if (obj == null) return string.Empty;

            var type = obj.GetType();
            var sb = new StringBuilder();

            //публичные поля
            foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                var value = field.GetValue(obj);
                sb.Append(field.Name).Append('=').Append(value).Append(';');
            }

            // unused
            // foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            // {
            //     if (prop.CanRead)
            //         sb.Append(prop.Name).Append('=').Append(prop.GetValue(obj)).Append(';');
            // }

            return sb.ToString().TrimEnd(';');
        }

        
        public static T MyDeserialize<T>(string data) where T : new()
        {
            var obj = new T();
            var type = typeof(T);

            if (string.IsNullOrWhiteSpace(data))
                return obj;

            var pairs = data.Split(';', StringSplitOptions.RemoveEmptyEntries);

            foreach (var pair in pairs)
            {
                var parts = pair.Split('=', 2);
                if (parts.Length != 2) continue;

                string name = parts[0].Trim();
                string valueStr = parts[1].Trim();

                var field = type.GetField(name, BindingFlags.Public | BindingFlags.Instance);
                if (field != null)
                {
                    object? value = Convert.ChangeType(valueStr, field.FieldType);
                    field.SetValue(obj, value);
                }
            }

            return obj;
        }

        static void Main(string[] args)
        {
            const int Iterations = 10000; // можно поставить 1000 / 10000 / 100000

            F original = F.Get();

            Console.WriteLine("=== Сериализация / Десериализация ===\n");
            Console.WriteLine($"Сериализуемый класс: class F {{ int i1, i2, i3, i4, i5; }}");
            Console.WriteLine($"Количество итераций: {Iterations}\n");


            // 1. Моя serialize

            string mySerialized = "";
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < Iterations; i++)
            {
                mySerialized = MySerialize(original);
            }

            sw.Stop();
            long mySerializeMs = sw.ElapsedMilliseconds;

            Console.WriteLine("Мой Reflection (сериализация):");
            Console.WriteLine($"Полученная строка: {mySerialized}");
            Console.WriteLine($"Время на сериализацию = {mySerializeMs} мс\n");


            // 2. Мой decerialize 

            F myDeserialized = null!;
            sw.Restart();

            for (int i = 0; i < Iterations; i++)
            {
                myDeserialized = MyDeserialize<F>(mySerialized);
            }

            sw.Stop();
            long myDeserializeMs = sw.ElapsedMilliseconds;

            Console.WriteLine("Мой Reflection (десериализация):");
            Console.WriteLine($"Результат: i1={myDeserialized.i1}, i2={myDeserialized.i2}, i3={myDeserialized.i3}, i4={myDeserialized.i4}, i5={myDeserialized.i5}");
            Console.WriteLine($"Время на десериализацию = {myDeserializeMs} мс\n");

            
            // 3. Стандартный механизм
            
            string jsonSerialized = "";
            sw.Restart();

            for (int i = 0; i < Iterations; i++)
            {
                jsonSerialized = JsonSerializer.Serialize(original);
            }

            sw.Stop();
            long jsonSerializeMs = sw.ElapsedMilliseconds;

            Console.WriteLine("System.Text.Json (сериализация):");
            Console.WriteLine($"Полученная строка: {jsonSerialized}");
            Console.WriteLine($"Время на сериализацию = {jsonSerializeMs} мс\n");

            // Десериализация JSON
            F jsonDeserialized = null!;
            sw.Restart();

            for (int i = 0; i < Iterations; i++)
            {
                jsonDeserialized = JsonSerializer.Deserialize<F>(jsonSerialized)!;
            }

            sw.Stop();
            long jsonDeserializeMs = sw.ElapsedMilliseconds;

            Console.WriteLine("System.Text.Json (десериализация):");
            Console.WriteLine($"Результат: i1={jsonDeserialized.i1}, i2={jsonDeserialized.i2}, i3={jsonDeserialized.i3}, i4={jsonDeserialized.i4}, i5={jsonDeserialized.i5}");
            Console.WriteLine($"Время на десериализацию = {jsonDeserializeMs} мс\n");

            
            // 4. Замер времени вывода
           
            sw.Restart();
            Console.WriteLine("Тестовый вывод текста в консоль для замера времени");
            sw.Stop();
            Console.WriteLine($"Время на вывод текста в консоль = {sw.ElapsedMilliseconds} мс\n");

            
            // Итоговый блок 
            
            Console.WriteLine("========== РЕЗУЛЬТАТ ДЛЯ ОТПРАВКИ ==========");
            Console.WriteLine($"Сериализуемый класс: class F {{ int i1, i2, i3, i4, i5; }}");
            Console.WriteLine($"код сериализации-десериализации: Reflection (поля через GetFields/SetValue)");
            Console.WriteLine($"количество замеров: {Iterations} итераций");
            Console.WriteLine($"мой рефлекшен:");
            Console.WriteLine($"Время на сериализацию = {mySerializeMs} мс");
            Console.WriteLine($"Время на десериализацию = {myDeserializeMs} мс");
            Console.WriteLine($"стандартный механизм (System.Text.Json):");
            Console.WriteLine($"Время на сериализацию = {jsonSerializeMs} мс");
            Console.WriteLine($"Время на десериализацию = {jsonDeserializeMs} мс");
            Console.WriteLine("============================================");
        }
    }
}