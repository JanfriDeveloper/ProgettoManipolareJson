using System;
using Newtonsoft.Json.Linq;

namespace workWithJosn
{
    public class JsonHelper_old
    {
        /// <summary>
        /// Naviga un percorso JSON (separato da punti) e restituisce il token finale.
        /// Gli indicatori di array '[]' vengono ignorati in navigazione (si assume l'elemento).
        /// </summary>
        /// <param name="rootObject">L'oggetto JObject di partenza.</param>
        /// <param name="path">Il percorso (es. "data.items.entry.glEntryDetailFI").</param>
        /// <returns>Il JToken finale, o null se il percorso non è valido.</returns>
        public static JToken NavigatePath(JObject rootObject, string path)
        {
            JToken currentToken = rootObject;

            // Pulizia e suddivisione del percorso
            // Rimuove i simboli '[]' per la navigazione (poiché non sono usati per l'indice)
            string cleanedPath = path.Replace("[]", "").Replace(" ", "");
            string[] parts = cleanedPath.Split('.');

            foreach (string part in parts)
            {
                if (string.IsNullOrEmpty(part)) continue;

                // Se il token corrente è un array (JArray), dobbiamo decidere quale elemento prendere.
                // Per il tuo scopo (sapere il tipo della *struttura* a quel livello), 
                // assumiamo che se stiamo navigando un array, vogliamo il primo elemento.
                if (currentToken.Type == JTokenType.Array)
                {
                    JArray array = (JArray)currentToken;
                    if (array.Count == 0)
                    {
                        // Non possiamo navigare oltre se l'array è vuoto
                        return null;
                    }
                    // Passiamo al primo elemento dell'array per continuare la navigazione
                    currentToken = array[0];
                }

                // Tentiamo di accedere alla proprietà per nome
                if (currentToken.Type == JTokenType.Object)
                {
                    currentToken = currentToken[part];
                }
                else
                {
                    // La parte non è un oggetto, quindi non possiamo cercare la proprietà
                    return null;
                }

                // Se la navigazione fallisce
                if (currentToken == null)
                {
                    return null;
                }
            }

            return currentToken;
        }

        /// <summary>
        /// Verifica se il JToken finale del percorso è di tipo Array.
        /// </summary>
        public static bool IsFinalElementAnArray(JObject rootObject, string path)
        {
            JToken finalToken = NavigatePath(rootObject, path);

            if (finalToken == null)
            {
                Console.WriteLine($"AVVISO: Il percorso '{path}' non ha trovato un elemento nel JSON.");
                return false;
            }

            // Il tuo percorso è "data.items[].entry.glEntryDetailFI[]"
            // L'elemento finale Trovato è l'oggetto JObject 'entry'
            // Quindi dobbiamo guardare il tipo della proprietà 'glEntryDetailFI' DENTRO l'elemento finale.

            // Estrai l'ultima chiave del percorso (es. "glEntryDetailFI")
            string[] parts = path.Split('.');
            string finalKey = parts[parts.Length - 1].Replace("[]", "");

            if (finalToken.Type == JTokenType.Object)
            {
                JToken targetToken = finalToken[finalKey];
                return targetToken != null && targetToken.Type == JTokenType.Array;
            }

            // Se il token finale è già un array, restituiamo true (utile se il percorso finisse prima)
            return finalToken.Type == JTokenType.Array;
        }
    }
}
