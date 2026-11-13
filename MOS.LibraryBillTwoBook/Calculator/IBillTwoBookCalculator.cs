using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.LibraryBillTwoBook.Calculator
{
    public interface IBillTwoBookCalculator
    {
        BillCalcResult Calculate(BillCalcInput input);
    }
}
