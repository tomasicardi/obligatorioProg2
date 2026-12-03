using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Obligatorio_Entidades;

public abstract class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public string Email { get; set; }
    public string Direccion { get; set; }
    public bool Activo { get; set; } = true;

    public abstract TipoCliente ObtenerTipo();

    public TipoCliente Tipo => ObtenerTipo();
    public string Identificacion => ObtenerIdentificacion();

    public abstract string ObtenerIdentificacion();

    // Los largos máximos son los de la tabla cliente
    public virtual List<string> Validar()
    {
        var errores = new List<string>();
        if (string.IsNullOrWhiteSpace(Nombre)) errores.Add("El nombre es obligatorio.");
        else if (Nombre.Length > 50) errores.Add("El nombre no puede superar los 50 caracteres.");

        if (string.IsNullOrWhiteSpace(Telefono)) errores.Add("El teléfono es obligatorio.");
        else if (Telefono.Length > 15) errores.Add("El teléfono no puede superar los 15 caracteres.");

        if (string.IsNullOrWhiteSpace(Email)) errores.Add("El email es obligatorio.");
        else if (!Email.Contains("@") || !Email.Contains(".")) errores.Add("El email no tiene un formato válido.");
        else if (Email.Length > 50) errores.Add("El email no puede superar los 50 caracteres.");

        if (string.IsNullOrWhiteSpace(Direccion)) errores.Add("La dirección es obligatoria.");
        else if (Direccion.Length > 60) errores.Add("La dirección no puede superar los 60 caracteres.");
        return errores;
    }

    public void Desactivar()
    {
        Activo = false;
    }

    public override string ToString() => Nombre;

    protected static bool SoloNumeros(string texto)
    {
        return !string.IsNullOrEmpty(texto) && texto.All(char.IsDigit);
    }
}

public class Particular : Cliente
{
    public string Documento { get; set; }

    public override TipoCliente ObtenerTipo() => TipoCliente.Particular;
    public override string ObtenerIdentificacion() => Documento;

    public override List<string> Validar()
    {
        var errores = base.Validar();
        if (string.IsNullOrWhiteSpace(Documento)) errores.Add("El documento es obligatorio.");
        else if (!SoloNumeros(Documento) || Documento.Length < 7 || Documento.Length > 8)
            errores.Add("El documento debe tener 7 u 8 números, sin puntos ni guion.");
        return errores;
    }
}

public class Empresa : Cliente
{
    public string Rut { get; set; }

    public override TipoCliente ObtenerTipo() => TipoCliente.Empresa;
    public override string ObtenerIdentificacion() => Rut;

    public override List<string> Validar()
    {
        var errores = base.Validar();
        if (string.IsNullOrWhiteSpace(Rut)) errores.Add("El RUT es obligatorio.");
        else if (!SoloNumeros(Rut) || Rut.Length != 12) errores.Add("El RUT debe tener 12 números.");
        return errores;
    }
}

public class Organizacion : Cliente
{
    public string Rut { get; set; }
    public string TipoOrganizacion { get; set; }

    public override TipoCliente ObtenerTipo() => TipoCliente.Organizacion;
    public override string ObtenerIdentificacion() => Rut;

    public override List<string> Validar()
    {
        var errores = base.Validar();
        if (string.IsNullOrWhiteSpace(Rut)) errores.Add("El RUT es obligatorio.");
        else if (!SoloNumeros(Rut) || Rut.Length != 12) errores.Add("El RUT debe tener 12 números.");
        if (string.IsNullOrWhiteSpace(TipoOrganizacion)) errores.Add("El tipo de organización es obligatorio.");
        else if (TipoOrganizacion.Length > 30) errores.Add("El tipo de organización no puede superar los 30 caracteres.");
        return errores;
    }
}
