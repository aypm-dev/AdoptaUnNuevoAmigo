using System;
using System.Collections.Generic;
using System.Text;

namespace Abstracciones.ML
{
    public interface IModeloAdopcion
    {

        ModeloInfo? Info { get; }
        (float Probabilidad, ModeloInfo Info) Predecir(AdopcionFeatures f);
        ModeloInfo Entrenar(IReadOnlyList<AdopcionDato> datos, string origen);

    }
}
