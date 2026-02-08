using System.Diagnostics;
using System.Text;

using Microsoft.Win32;

namespace Cw25_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*//unsafe
            //{
            //    int a = 10;
            //    int* b = &a;

            //    Console.WriteLine(*b);
            //}
            byte[] data = new byte[10_000_000];
            new Random().NextBytes(data);

            var sw = Stopwatch.StartNew();

            //1001000 - 72
            //1100111 - 67
            //0101111 - 47

            xorAnsafe(data, 67);

            xorAnsafe(data, 67);
            sw.Stop();
            Console.WriteLine("XorSafe:" + sw.ElapsedMilliseconds);*/


            //RegistryKey key = Registry.CurrentUser.CreateSubKey("MySubKey");
            //key.SetValue("Name", "Misha");

            //object value = Registry.CurrentUser.OpenSubKey("MySubKey").GetValue("Name");
            //Console.WriteLine(value);
            string answ = "";
            while (answ != "0") {
                Console.WriteLine("1-read");
                Console.WriteLine("2-write");
                Console.WriteLine("0-close");
                answ = Console.ReadLine();
                if (answ == "1")
                {
                    string name;
                    string path;
                    Console.WriteLine("Write name of value:");
                    name = Console.ReadLine();
                    Console.WriteLine("Write path:");
                    path = Console.ReadLine();
                    read(path, name);
                }
                else if (answ == "2") {
                    string path;
                    string name;
                    string value;
                    Console.WriteLine("Write path:");
                    path = Console.ReadLine();
                    Console.WriteLine("Write name of value:");
                    name = Console.ReadLine();
                    Console.WriteLine("Write value:");
                    value = Console.ReadLine();
                    write(path, name, value);

                }

            }
        }
        static void read(string path, string name) {
            object value = Registry.CurrentUser.OpenSubKey(path).GetValue(name);
            Console.WriteLine(value);
        }
        static void write(string path, string name, string value) {
            RegistryKey key = Registry.CurrentUser.CreateSubKey(path);
            key.SetValue(name, value);
        }
        static void xorSafe(byte[] data, byte key)
        {
            for (int i = 0; i < data.Length; i++) { 
                data[i] ^= key;
            }
        }

        static unsafe void xorAnsafe(byte[] data, byte key)
        {
            fixed (byte* ptr = data) {
                byte* current = ptr;
                byte* end = ptr + data.Length;

                while (current < end)
                {
                    *current ^= key;
                    current++;
                }
            }
        }
    }
}
