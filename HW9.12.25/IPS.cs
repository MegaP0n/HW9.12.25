using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW9._12._25
{
    public interface IPS
    {
        void DisplayNotification(string message);
        void DisplayMessage(string message);
        void DisplayError(string message);
    }
}
