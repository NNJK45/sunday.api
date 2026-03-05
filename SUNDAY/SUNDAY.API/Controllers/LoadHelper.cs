using SUNDAY.TOOLS.FileConverter;
using System.Runtime.InteropServices;

namespace SUNDAY.API.Controllers
{
    public static class LoadHelper
    {
        public static void LoadNativeLibrary()
        {

            Console.WriteLine("OOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO");
            Console.WriteLine("LoadNativeLibrary");
            Console.WriteLine("OOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO");

            var context = new CustomAssemblyLoadContext();

            string libPath = null;

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                libPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll");
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Console.WriteLine("Current Directory: " + Directory.GetCurrentDirectory());
                var test = System.IO.File.Exists(System.IO.Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.so"));
                Console.WriteLine("File exists: " + test);
                libPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(),  "libwkhtmltox.so");
            }

            if (libPath == null || !System.IO.File.Exists(libPath))
            {
                throw new FileNotFoundException($"Impossible de charger la librairie native libwkhtmltox");
            }

            context.LoadUnmanagedLibrary(libPath);
        }

    }
}
