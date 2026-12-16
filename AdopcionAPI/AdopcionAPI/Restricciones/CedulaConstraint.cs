using System.Globalization;
using System.Text.RegularExpressions;

namespace AdopcionAPI.Restricciones;

/// <summary>
/// Restricción de ruta personalizada: {cedula:cedulaCR}.
/// Valida cédulas sin guiones ni espacios (9 a 20 caracteres alfanuméricos).
/// Si el valor no cumple el formato, la ruta no coincide y ASP.NET Core devuelve 404.
/// </summary>
public partial class CedulaConstraint : IRouteConstraint
{
    [GeneratedRegex(@"^[A-Za-z0-9]{9,20}$")]
    private static partial Regex PatronCedula();

    public bool Match(
        HttpContext? httpContext,
        IRouter? route,
        string routeKey,
        RouteValueDictionary values,
        RouteDirection routeDirection)
    {
        if (!values.TryGetValue(routeKey, out var valor) || valor is null)
            return false;

        var texto = Convert.ToString(valor, CultureInfo.InvariantCulture);
        return !string.IsNullOrWhiteSpace(texto) && PatronCedula().IsMatch(texto);
    }
}
