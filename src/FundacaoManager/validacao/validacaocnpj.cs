using System.Text.RegularExpressions;

namespace FundacaoManager.Validators;

public static class CnpjValidator
{
    public static string Normalizar(string? cnpj)
    {
        return Regex.Replace(
            cnpj ?? string.Empty,
            @"[.\-/\s]",
            ""
        ).ToUpperInvariant();
    }

    public static bool Validar(string? cnpj)
    {
        cnpj = Normalizar(cnpj);

        if (!Regex.IsMatch(cnpj, @"^[A-Z0-9]{12}[0-9]{2}$"))
        {
            return false;
        }

        if (cnpj.All(c => c == cnpj[0]))
        {
            return false;
        }

        int[] pesosPrimeiro = 
            { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        int[] pesosSegundo = 
            { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        string baseCnpj = cnpj.Substring(0, 12);

        int primeiroDigito = CalcularDigito(
            baseCnpj, pesosPrimeiro
        );

        int segundoDigito = CalcularDigito(
            baseCnpj + primeiroDigito, pesosSegundo
        );

        return cnpj.EndsWith(
            $"{primeiroDigito}{segundoDigito}"
        );
    }

    private static int CalcularDigito(
        string valor, int[] pesos)
    {
        int soma = 0;

        for (int i = 0; i < pesos.Length; i++)
        {
            soma += (valor[i] - '0') * pesos[i];
        }

        int resto = soma % 11;

        return resto < 2 ? 0 : 11 - resto;
    }
}