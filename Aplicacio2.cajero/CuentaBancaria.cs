using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacio2.cajero
{
    internal class CuentaBancaria
    {
        private decimal saldo = 0;
        private string NumerodeCuenta { get; set; }
        public string Titular { get; set; }
        private string ClaveInterbancaria { get; set; }


        public CuentaBancaria(string numeroDeCuenta, string titular, decimal saldoInicial, string claveInterbancaria)
        {
            NumerodeCuenta = numeroDeCuenta;
            Titular = titular;
            saldo = saldoInicial;
            ClaveInterbancaria = claveInterbancaria;
        }
        public void Depositar(decimal monto)
        {
            if (monto > 0)
            {
                saldo += monto;
            }
            else
            {
                throw new ArgumentException("El monto a depositar debe ser positivo.");
            }
        }
        public void Retirar(decimal monto)
        {
            if (monto > 0 && monto <= saldo)
            {
                saldo -= monto;
            }
            else
            {
                throw new ArgumentException("El monto a retirar es inválido.");
            }
        }
        public decimal ObtenerSaldo()
        {
            return saldo;
        }

        internal void Depositar(Action<decimal> depositar)
        {
            throw new NotImplementedException();
        }
    }
}
