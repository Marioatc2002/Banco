using Banco.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco.ReglasDeNegocio.Reglas
{
    public class UnitOfWork: IUnitOfWork
    {
        public IAhorroReglasDeNegocio Ahorro { get; }
        public IClienteReglasDeNegocio Cliente { get; }
        public IEstadoReglasDeNegocio Estado { get; }

        public UnitOfWork


    }
}
