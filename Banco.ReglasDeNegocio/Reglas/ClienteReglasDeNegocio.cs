using Banco.Core.Dtos;
using Banco.Core.Interfaces;
using Banco.Core.IServices;
using Banco.Core.Repositorio.Entidades;
using Banco.Core.Repositorio.Interfaces;
using Banco.ReglasDeNegocio.Helpers;

namespace Banco.ReglasDeNegocio.Reglas
{
    internal class ClienteReglasDeNegocio(IRepositorio repositorio, ICurpService curpService, IEstadoReglasDeNegocio estadoReglasDeNegocio) : IClienteReglasDeNEgocio
    {
        private readonly IRepositorio _repositorio = repositorio;
        private readonly ICurpService _curpService = curpService;
        private readonly IEstadoReglasDeNegocio _estadoReglasDeNegocio = estadoReglasDeNegocio;

        public async Task<IdDto> AgregarAsync(ClienteDtoIn cliente)
        {
            ClienteEntidad entidad;
            entidad = cliente.ToEntidad();
            entidad.Curp = await ObtenerCurpAsync(cliente);
            entidad.Id = await _repositorio.Cliente.AgregarAsync(entidad);
            await agregarAhorro(entidad);

            return new IdDto { Encodedkey = cliente.EncodedKey, Id = entidad.Id};
        }

        private async Task agregarAhorro(ClienteEntidad entidad)
        {
            AhorroEntidad ahorroEntidad;

            ahorroEntidad = new AhorroEntidad
            {
                Nombre = "Ahorro",
                ClienteEncodedkey = entidad.EncodedKey,
                ClienteId = entidad.Id
            };

            await _repositorio.Ahorro.AgregarAsync(ahorroEntidad);
        }

        private async Task<string> ObtenerCurpAsync(ClienteDtoIn cliente)
        {
            SolicitudDeCurpDtoIn solicitudDeCurpDtoIn;
            string curp;

            solicitudDeCurpDtoIn = new SolicitudDeCurpDtoIn
            {
                Nombres = cliente.Nombre,
                primerApellido = cliente.PrimerApellido,
                segundoApellido = cliente.SegundoApellido,
                FechaDeNacimiento = cliente.FechaDeNacimiento,
                Sexo = cliente.Sexo,
                Estado = _estadoReglasDeNegocio.ObtenerPorId(cliente.EstadoDeNacimiento)
            };

            curp = await _curpService.GenerarCurp(solicitudDeCurpDtoIn);

            curp = string.Empty;

            return curp;
        }

        public async Task<TokenDto> IniciarSesionAsync(InicioDeSesionDto inicioDeSesion)
        {
            
            TokenDto tokenDto;
            ClienteDto cliente;
            ClienteEntidad clienteEntidad;

            clienteEntidad = await _repositorio.Cliente.ObtenerAsync(cliente.EncodedKey);
            if (clienteEntidad is null)
            {
                string curp;

                curp = await ObtenerCurpAsync(cliente);
                clienteEntidad = await _repositorio.Cliente.ObtenerPorCurpAsync(curp);
                if (clienteEntidad is null)
                {
                    return null;
                }
            }


            DateTime fechaDeExpiracion = DateTime.Now.AddMinutes(20);

            return null;
        }

        public async Task<ClienteDto> ObtenerAsync(ClienteDtoIn cliente)
        {
            ClienteDto clienteDto;
            ClienteEntidad clienteEntidad;

            clienteEntidad = await _repositorio.Cliente.ObtenerAsync(cliente.EncodedKey);
            if (clienteEntidad is null)
            {
                string curp;

                curp = await ObtenerCurpAsync(cliente);
                clienteEntidad = await _repositorio.Cliente.ObtenerPorCurpAsync(curp);
                if (clienteEntidad is null)
                {
                    return null;
                }
            }
            clienteDto = clienteEntidad.ToDto();

            return clienteDto;
        }
    }
}
