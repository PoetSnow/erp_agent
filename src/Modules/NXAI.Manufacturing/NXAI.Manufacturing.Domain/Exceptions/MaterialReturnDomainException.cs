namespace NXAI.Manufacturing.Domain.Exceptions;

/// <summary>生产退料领域业务异常基类。</summary>
/// <param name="message">可读错误信息。</param>
public class MaterialReturnDomainException(string message) : Exception(message);

/// <summary>退料单不存在。</summary>
public sealed class MaterialReturnNotFoundException() : MaterialReturnDomainException("生产退料单不存在");
