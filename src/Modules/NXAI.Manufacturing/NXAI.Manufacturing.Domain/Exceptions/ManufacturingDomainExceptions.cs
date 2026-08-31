namespace NXAI.Manufacturing.Domain.Exceptions;

public class ManufacturingDomainException(string message) : Exception(message);

public class WorkOrderDomainException(string message) : ManufacturingDomainException(message);

public class WorkOrderIssueDomainException(string message) : ManufacturingDomainException(message);
