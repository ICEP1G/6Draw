using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Draw.Web.Shared
{
    public class ClockTimerService
    {
        private readonly IJSRuntime _jsRuntime;
        public ClockTimerService(IJSRuntime jSRuntime)
        {
            _jsRuntime= jSRuntime;
        }

        public void GetTimeFromCounter(int[] timeTab)
        {
            //UpdateTimer(timeTab);
            _jsRuntime.InvokeVoidAsync("UpdateTimerToTheClient", timeTab);
        }
    }
}
