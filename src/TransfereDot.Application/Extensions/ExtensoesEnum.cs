using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace TransfereDot.Application.Extensions;

public static class ExtensoesEnum
{
    public static string ObterDescricao(this Enum valor)
    {
        if (valor == null)
            return string.Empty;

        var membro = valor.GetType().GetMember(valor.ToString()).FirstOrDefault();
        if (membro == null)
            return valor.ToString();

        var display = membro.GetCustomAttribute<DisplayAttribute>();
        if (display != null && !string.IsNullOrWhiteSpace(display.Name))
            return display.Name;

        var descricao = membro.GetCustomAttribute<DescriptionAttribute>();
        if (descricao != null && !string.IsNullOrWhiteSpace(descricao.Description))
            return descricao.Description;

        return valor.ToString();
    }
}
