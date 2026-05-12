namespace Empresa360.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataAlteracao { get; set; }
    public Guid UsuarioCriacaoId { get; set; }
    public Guid? UsuarioAlteracaoId { get; set; }
    public bool Ativo { get; set; } = true;
}

public abstract class BaseEmpresaEntity : BaseEntity
{
    public Guid EmpresaId { get; set; }
}
