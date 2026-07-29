using app.Models;
using System.Collections.Generic;

namespace app.Services;

public interface ISalesService
{
    IEnumerable<SaleTransaction> GetAll();
    void RecordSale(SaleTransaction transaction);
}
