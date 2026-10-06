// Aluno: Enzo Gabriel da Rocha
using System;
using System.IO;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

namespace gcgcg
{
    public static class Program
    {
        private static void Main()
        {
            // Shaders são copiados para a saída: funciona também ao executar fora da pasta do projeto.
            Directory.SetCurrentDirectory(AppContext.BaseDirectory);
            var nativeSettings = new NativeWindowSettings
            {
                ClientSize = new Vector2i(800, 800),
                Title = "CG_N2_3",
                APIVersion = new Version(3, 3),
                Profile = ContextProfile.Core,
                Flags = ContextFlags.ForwardCompatible
            };
            var settings = new GameWindowSettings { UpdateFrequency = 60 };
            using var window = new Mundo(settings, nativeSettings);
            window.Run();
        }
    }
}
