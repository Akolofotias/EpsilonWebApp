using EpsilonWebApp.Models;
using System.Xml;

namespace EpsilonWebApp.Services
{
    public class NamePrinter
    {
        public string PrintName<T>(T entity) where T : INamePrint
        {
            return entity.Name;
        }
    }
}