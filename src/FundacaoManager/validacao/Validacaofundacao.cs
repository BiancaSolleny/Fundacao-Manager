using System.Net.Mail;
using System.Text.RegularExpressions;
using FundacaoManager.Modelos;

namespace FundacaoManager.Validacao;

public static class ValidadorFundacao
{
    public static void Validar(Fundacao fundacao)
    {
        if (string.IsNullOrWhiteSpace(fundacao.Nome))
        {
            throw new ArgumentException(
                "O nome da fundacao e' obrigatorio."
            );
        }

        if (!ValidadorCNPJ.Validar(fundacao.Cnpj))
        {
            throw new ArgumentException(
                "Informe um CNPJ valido."
            );
        }

        if (!ValidarEmail(fundacao.Email))
        {
            throw new ArgumentException(
                "Informe um e-mail valido."
            );
        }

        if (!ValidarTelefone(fundacao.Telefone))
        {
            throw new ArgumentException(
                "Informe um telefone valido."
            );
        }

        if (string.IsNullOrWhiteSpace(fundacao.Instituicao))
        {
            throw new ArgumentException(
                "A instituicao apoiada e' obrigatoria."
            );
        }
    }

    private static bool ValidarEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        email = email.Trim();

        return MailAddress.TryCreate(email, out var endereco)
            && endereco.Address == email;
    }

    private static bool ValidarTelefone(string? telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
        {
            return false;
        }

        string numero = Regex.Replace(
            telefone, @"[()\s-]", ""
        );

        return Regex.IsMatch(numero, @"^[0-9]{10,11}$");
    }
}