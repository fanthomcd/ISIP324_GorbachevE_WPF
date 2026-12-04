using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE
{
    public partial class case_
    {
        public string SupportedFormFactors =>
            string.Join(", ", boardformfactorcase_.Select(x => x.formfactor_.name));
    }

    public partial class processorcooler_
    {
        public string SupportedSockets =>
            string.Join(", ", socketprocessorcooler_.Select(x => x.socket_.name));
    }
    public partial class basepart_
    {
        public string Specs
        {
            get
            {
                if (cpu_ != null)
                    return $"Сокет: {cpu_.socket_?.name}, Ядер: {cpu_.numberofcores}, {cpu_.basecorefrequency}-{cpu_.maxcorefrequency} ГГц, TDP: {cpu_.thermalpower} Вт";
                if (gpu_ != null)
                    return $"Память: {gpu_.videomemory} ГБ, Шина: {gpu_.memorybus} бит, Рек. БП: {gpu_.recommendpower} Вт";
                if (ram_ != null)
                    return $"Тип: {ram_.memorytype_?.name}, {ram_.capacity} ГБ ({ram_.count} шт.), {ram_.ghz} МГц, {ram_.timings}";
                if (motherboard_ != null)
                    return $"Сокет: {motherboard_.socket_?.name}, {motherboard_.formfactor_?.name}, ОЗУ: {motherboard_.memorytype_?.name} ({motherboard_.memoryslots} сл.)";
                if (case_ != null)
                    return $"Размер: {case_.casesize_?.name}, Вентиляторов: {case_.fans}, Слотов: {case_.expansionslots}";
                if (powersupply_ != null)
                    return $"Мощность: {powersupply_.power} Вт, {powersupply_.certificate_?.name}";
                if (processorcooler_ != null)
                    return $"Трубок: {processorcooler_.heatpipes}, Шум: {processorcooler_.noiselevel} дБ, Вентилятор: {processorcooler_.fandimension_?.name}";
                if (storagedevice_ != null)
                    return $"{storagedevice_.storagedevicetype_?.name}, {storagedevice_.capacity} ГБ, {storagedevice_.storagedeviceinterface_?.name}";

                return "Без дополнительных характеристик";
            }
        }
    }

    public partial class assembly_
    {
        public List<basepart_> PartsList => partassembly_.Select(pa => pa.basepart_).ToList();

        public decimal TotalPrice => partassembly_.Sum(pa => pa.basepart_.price);

        public string AuthorText => $"Автор: {author}";
    }
}