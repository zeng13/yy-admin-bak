using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YY.Admin.ViewModels;

namespace YY.Admin.Core.EventBus
{
    public class ThemeChangedEvent : PubSubEvent<ThemeSettings> { }
}
