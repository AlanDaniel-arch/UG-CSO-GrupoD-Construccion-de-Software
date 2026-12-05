// Archivo:   Unitarias/ValidadorClienteTests.cs
// Propósito: Pruebas de la validación defensiva de clientes (RNF-02) y del estado del servicio.
// Proyecto:  ISP Manager · Grupo D · Construcción de Software · Universidad de Guayaquil

using SistemaGestionISP.Excepciones;
using SistemaGestionISP.Models;
using SistemaGestionISP.Servicios;

namespace SistemaGestionISP.Tests.Unitarias
{
    /// <summary>Pruebas de <see cref="ValidadorCliente"/> (técnica T2 de Tolerancia_a_Fallos.md).</summary>
    public class ValidadorClienteTests
    {
        private static Cliente ClienteValido() => new()
        {
            Identificacion = "0912345675",
            NombresApellidos = "Cliente de Prueba",
            Direccion = "Av. Siempre Viva 123",
            Telefono = "0990000000",
            Correo = "cliente@ejemplo.ec",
            FechaRegistro = DateTime.Today
        };

        [Theory]
        [InlineData("0912345675")]        // cédula válida (Guayas)
        [InlineData("1700000019")]        // cédula válida (Pichincha)
        [InlineData("0912345675001")]     // RUC de persona natural
        public void TryValidarIdentificacion_Validas_DevuelveTrue(string identificacion)
        {
            Assert.True(ValidadorCliente.TryValidarIdentificacion(identificacion, out string detalle));
            Assert.Equal(string.Empty, detalle);
        }

        [Theory]
        [InlineData("", "vacía")]
        [InlineData("091234567", "10 dígitos")]
        [InlineData("09123456AB", "10 dígitos")]
        [InlineData("2512345675", "provincia")]
        [InlineData("0962345675", "tercer dígito")]
        [InlineData("0912345674", "verificador")]
        [InlineData("0912345675002", "001")]
        public void TryValidarIdentificacion_Invalidas_DevuelveFalseConMotivo(string identificacion, string motivo)
        {
            Assert.False(ValidadorCliente.TryValidarIdentificacion(identificacion, out string detalle));
            Assert.Contains(motivo, detalle);
        }

        [Fact]
        public void Validar_ClienteCorrecto_NoLanzaExcepcion()
        {
            ValidadorCliente.Validar(ClienteValido());
        }

        [Theory]
        [InlineData(nameof(Cliente.Identificacion), "1234567890", "Cédula o RUC")]
        [InlineData(nameof(Cliente.NombresApellidos), "   ", "Nombres y apellidos")]
        [InlineData(nameof(Cliente.Direccion), "", "Dirección")]
        [InlineData(nameof(Cliente.Telefono), "099-ABC", "Teléfono")]
        [InlineData(nameof(Cliente.Correo), "sin-arroba", "Correo")]
        public void Validar_CampoInvalido_LanzaValidacionExceptionConElCampo(string propiedad, string valor, string campo)
        {
            var cliente = ClienteValido();
            typeof(Cliente).GetProperty(propiedad)!.SetValue(cliente, valor);

            var ex = Assert.Throws<ValidacionException>(() => ValidadorCliente.Validar(cliente));

            Assert.Equal(campo, ex.Campo);
        }

        [Fact]
        public void Validar_NombreMasLargoQueLaColumna_LanzaValidacionException()
        {
            var cliente = ClienteValido();
            cliente.NombresApellidos = new string('A', 151); // clientes.nombres_apellidos es VARCHAR(150)

            Assert.Throws<ValidacionException>(() => ValidadorCliente.Validar(cliente));
        }

        [Fact]
        public void Validar_FechaDeRegistroFutura_LanzaValidacionException()
        {
            var cliente = ClienteValido();
            cliente.FechaRegistro = DateTime.Today.AddDays(1);

            Assert.Throws<ValidacionException>(() => ValidadorCliente.Validar(cliente));
        }

        [Theory]
        [InlineData("activo", EstadoServicio.Activo)]
        [InlineData(" SUSPENDIDO ", EstadoServicio.Suspendido)]
        [InlineData("Pendiente", EstadoServicio.Pendiente)]
        public void ValidarEstadoServicio_TextoValido_DevuelveElEnum(string texto, EstadoServicio esperado)
        {
            Assert.Equal(esperado, ValidadorCliente.ValidarEstadoServicio(texto));
        }

        [Theory]
        [InlineData("Cancelado")]   // es un estado de contrato, no de servicio
        [InlineData("7")]           // un número no debe aceptarse como valor del enum
        [InlineData("")]
        [InlineData(null)]
        public void ValidarEstadoServicio_TextoInvalido_LanzaValidacionException(string? texto)
        {
            Assert.Throws<ValidacionException>(() => ValidadorCliente.ValidarEstadoServicio(texto));
        }
    }
}
