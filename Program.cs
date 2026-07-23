
using System.Reflection;

var version = Assembly.GetExecutingAssembly().GetName().Version;
 
string sistema = "Windows 11";
String nombre = "Brahian";
String funcion = "Llevar el control de productos de la empresa TechStore SAS";
String modulos = "Usuario, Inventario, Ventas, Compras, Reportes";
int endpoints = 15;


Console.WriteLine($"Sistema operativo = {sistema}");
Console.WriteLine($"Desarrollador = {nombre}");
Console.WriteLine($"la version es = {version}");
Console.WriteLine($"funcion del programa = {funcion}");
Console.WriteLine($"modulos del programa = {modulos}");
Console.WriteLine($"Endpoints aproximados del programa = {endpoints}");

Console.Write("Escribe tu nombre: ");
string nombreUsuario = Console.ReadLine();

Console.Write("Escribe tu edad: ");
string edadUsuario = Console.ReadLine();

Console.Write("Escribe tu genero (F/M): ");
string generoUsuario = Console.ReadLine();

Console.Write("Eres soltero (S/N): ");
string esSolteroInput = Console.ReadLine();
bool esSoltero = esSolteroInput.ToUpper() == "S";

/*
PREGUNTAS DE REFLEXIÓN

1.¿Cuál es la diferencia entre lo que hizo dotnet build y lo que hizo dotnet run?

R// 'dotnet build' compila el código fuente, verifica que no existan errores 
    y genera los archivos binarios ejecutables en las carpetas bin y obj.
    'dotnet run' realiza automáticamente el proceso de compilación si hay cambios 
    y ejecuta inmediatamente la aplicación para verla en funcionamiento.

2.¿Por qué es seguro eliminar las carpetas bin/ y obj/, 
y qué archivo deberías configurar antes de compartir el proyecto con un compañero de equipo?

R// Es seguro eliminarlas porque son carpetas temporales de salida; todo su contenido se 
     vuelve a generar automáticamente la próxima vez que compiles el proyecto.

    Antes de compartir el proyecto, debes configurar el archivo '.gitignore' para excluir 
     estas carpetas (bin/ y obj/) y evitar subir archivos basura innecesarios al repositorio. 
*/