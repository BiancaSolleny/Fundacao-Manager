using System.Net.Mail;
using System.Text.RegularExpressions;
using FundacaoManager.Models;

namespace FundacaoManager.Validators;

public static class FundacaoValidator
{
    public static void Validar(Fundacao fundacao)
    {
        if (string.IsNullOrWhiteSpace(fundacao.Nome))
        {
            throw new ArgumentException(
                "O nome da fundação é obrigatório."
            );
        }

        if (!CnpjValidator.Validar(fundacao.Cnpj))
        {
            throw new ArgumentException(
                "Informe um CNPJ válido."
            );
        }

        if (!ValidarEmail(fundacao.Email))
        {
            throw new ArgumentException(
                "Informe um e-mail válido."
            );
        }

        if (!ValidarTelefone(fundacao.Telefone))
        {
            throw new ArgumentException(
                "Informe um telefone válido."
            );
        }

        if (string.IsNullOrWhiteSpace(fundacao.Instituicao))
        {
            throw new ArgumentException(
                "A instituição apoiada é obrigatória."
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