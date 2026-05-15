using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Progetto_C_
{
    public partial class Form1 : Form
    {
        private List<string> ricette;
        // Ultimi dati generati (popolati quando l'utente clicca su "Genera lista della spesa").
        // Последние сгенерированные данные (заполняются, когда пользователь нажимает "Генерировать список покупок").
        // Questi campi vengono utilizzati per memorizzare i dati dell'ultima ricetta generata.
        // Эти поля используются для сохранения данных последнего сгенерированного рецепта.
        private string? ultimoNome;
        private List<string>? ultimiIngredienti;
        private List<string>? ultimiDispensa;
        private List<string>? ultimiMancanti;
        private string? ultimoTestoRisultato;

        public Form1()
        {
            InitializeComponent();
            InitializeData();

            //serve per caricare le ricette da un file di testo e popolare la ListBox con i nomi delle ricette disponibili.
            // используется для загрузки рецептов из текстового файла и заполнения ListBox названиями доступных рецептов.
            lbRecipes.Items.Clear();
            foreach (var r in ricette)
            {
                lbRecipes.Items.Add(ExtractRecipeName(r));
            }
            if (lbRecipes.Items.Count > 0) lbRecipes.SelectedIndex = 0;
        }

        private void InitializeData()
        {
          
            // Ogni ricetta è una stringa che include il nome, gli ingredienti e la preparazione.
            // Каждый рецепт — это строка, которая содержит nome, ингредиенты и приготовление.
            ricette = new List<string>
            {
                "Torta Al Cioccolato e Panna. Ingredienti: cioccolato, farina, uova, zucchero, panna. Preparazione: sciogliere il cioccolato, mescolare gli ingredienti, cuocere in forno.",
                "Cannoli Siciliani. Ingredienti: ricotta, zucchero, farina, uova, cioccolato, canditi. Preparazione: preparare la cialda, farcire con crema di ricotta e decorare.",
                "Medovik. Ingredienti: miele, farina, zucchero, panna acida, burro. Preparazione: preparare strati di torta al miele e alternarli con crema di panna acida.",
                "Bavarese alle Fragole. Ingredienti: fragole, panna, zucchero, gelatina, latte. Preparazione: frullare le fragole, montare la panna, unire e rassodare in frigorifero.",
                "Croissant. Ingredienti: farina, lievito, burro, zucchero, latte. Preparazione: impastare, laminare con il burro, formare i cornetti e cuocere.",
                "Crostata alla Marmellata. Ingredienti: farina, burro, zucchero, uova, marmellata. Preparazione: preparare la frolla, stenderla, aggiungere la marmellata e cuocere.",
                "Cheesecake. Ingredienti: biscotti, burro, formaggio fresco, zucchero, uova. Preparazione: sbriciolare i biscotti, mescolare con il burro, preparare la crema e cuocere o raffreddare.",
                "Millefoglie. Ingredienti: pasta sfoglia, panna, zucchero, vaniglia. Preparazione: stendere la sfoglia, cuocere e assemblare con la crema o panna montata.",
                "Zuppa Inglese. Ingredienti: savoiardi, crema pasticcera, alchermes, cioccolato. Preparazione: alternare strati di savoiardi imbevuti e crema, decorare con cioccolato.",
                "Pączki. Ingredienti: farina, zucchero, lievito, latte, marmellata. Preparazione: preparare l'impasto, formare ciambelle, friggere e farcire con marmellata.",
                "Profiteroles. Ingredienti: farina, uova, burro, acqua, panna, cioccolato. Preparazione: preparare la pasta choux, formare i bigna', farcire e glassare.",
                "Tartufo al Cioccolato. Ingredienti: cioccolato, panna, burro, cacao. Preparazione: sciogliere il cioccolato, unire la panna, far raffreddare e formare le palline.",
            };
        }

        //serve per generare la lista della spesa quando l'utente clicca su "Genera lista della spesa"
        // используется для генерации списка покупок, когда пользователь нажимает "Генерировать список покупок"
        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            var data = BuildSelectedRecipeData();
            if (data == null) return;
            // salva i dati generati negli ultimi campi per poterli utilizzare quando l'utente clicca su "Salva HTML".
            // сохраняет сгенерированные данные в полях последних значений, чтобы использовать их при нажатии пользователем "Сохранить HTML".
            ultimoNome = data.Value.name;
            ultimiIngredienti = data.Value.ingredients;
            ultimiDispensa = data.Value.pantry;
            ultimiMancanti = data.Value.missing;
            ultimoTestoRisultato = data.Value.resultText;

            tbResult.Text = ultimoTestoRisultato;
        }

        // Restituisce i dati costruiti per la ricetta selezionata (nome, ingredienti, dispensa, mancanti, testo risultato).
        // Возвращает собранные данные для выбранного рецепта (название, ингредиенты, содержимое кладовой, отсутствующие продукты, текст результата).
        // Questo metodo analizza la ricetta selezionata e confronta gli ingredienti richiesti con quelli disponibili nella dispensa.
        // Этот метод анализирует выбранный рецепт и сравнивает требуемые ингредиенты с теми, что есть в кладовой.
        private (string name, List<string> ingredients, List<string> pantry, List<string> missing, string resultText)? BuildSelectedRecipeData()
        {
            if (lbRecipes.SelectedIndex < 0) return null;

            var recipe = ricette[lbRecipes.SelectedIndex];
            var name = ExtractRecipeName(recipe);
            var ingredients = ExtractIngredients(recipe);
            var pantryItems = ParsePantry(tbPantry.Text);

            var missing = ingredients.Where(i => !pantryItems.Contains(i, StringComparer.OrdinalIgnoreCase)).ToList();
            var present = ingredients.Where(i => pantryItems.Contains(i, StringComparer.OrdinalIgnoreCase)).ToList();

            //serve per costruire il testo da visualizzare nella TextBox del risultato, indicando gli ingredienti presenti e quelli mancanti.
            // используется для формирования текста, отображаемого в TextBox результата, указывая присутствующие и отсутствующие ингредиенты.
            // Costruisce una StringBuilder e aggiunge righe con:
            // - il nome della ricetta
            // - la lista degli ingredienti richiesti
            // - la lista degli ingredienti trovati in dispensa
            // - la lista degli ingredienti mancanti (lista della spesa)
            var sb = new System.Text.StringBuilder();

            // Aggiunge il nome della ricetta come prima riga.
            // Добавляет название рецепта в качестве первой строки.
            sb.AppendLine($"Ricetta: {name}");
            sb.AppendLine();

            // Elenca gli ingredienti richiesti, uno per riga.
            // Перечисляет требуемые ингредиенты, по одному на строку.
            sb.AppendLine("Ingredienti richiesti:");
            foreach (var ing in ingredients)
            {
                sb.AppendLine("- " + ing);
            }
            sb.AppendLine();

            // Elenca gli ingredienti presenti in dispensa; se non ce ne sono, stampa "(nessuno)".
            // Перечисляет ингредиенты, присутствующие в кладовой; если их нет, выводит "(nessuno)".
            sb.AppendLine("Ingredienti presenti in dispensa:");
            if (present.Any())
            {
                foreach (var p in present)
                {
                    sb.AppendLine("- " + p);
                }
            }
            else
            {
                sb.AppendLine("(nessuno)");
            }
            sb.AppendLine();

            // Costruisce la lista della spesa con gli ingredienti mancanti; se non ce ne sono, indica che non c'è nulla da comprare.
            // Формирует список покупок с отсутствующими ингредиентами; если их нет, указывает, что покупать нечего.
            //appendLine é una funzione che aggiunge una nuova riga al testo costruito
            sb.AppendLine("Lista della spesa (mancanti):");
            if (missing.Any())
            {
                foreach (var m in missing)
                {
                    sb.AppendLine("- " + m);
                }
            }
            else
            {
                sb.AppendLine("(nulla da comprare)");
            }

            // Restituisce i dati insieme al testo formato.
            // Возвращает данные вместе с сформированным текстом.
            return (name, ingredients, pantryItems, missing, sb.ToString());
        }

        private void BtnSaveHtml_Click(object? sender, EventArgs e)
        {
        // serve per salvare il risultato in un file HTML quando l'utente clicca su "Salva come HTML"
        // используется для сохранения результата в HTML-файл, когда пользователь нажимает "Сохранить как HTML"
            if (string.IsNullOrEmpty(ultimoTestoRisultato) || ultimoNome == null || ultimiIngredienti == null || ultimiDispensa == null || ultimiMancanti == null)
            {
                MessageBox.Show("Devi prima generare la lista premendo 'Genera lista della spesa' per poter salvare l'HTML.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var html = BuildHtml(ultimoNome, ultimiIngredienti, ultimiDispensa, ultimiMancanti);
            //serve per mostrare una finestra di dialogo
            // используется для отображения диалогового окна
            if (string.IsNullOrEmpty(html))
            {
                MessageBox.Show(
                    "Impossibile generare l'HTML perche` manca il file 'template.html' nella cartella dell'eseguibile o si � verificato un errore durante la lettura.\r\n" +
                    "Aggiungi 'template.html' al progetto e imposta 'Copy to Output Directory' su 'Copy if newer' o 'Copy always', poi riprova.",
                    "Template mancante", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // salvare file 
            // сохранение файла
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var path = Path.Combine(desktop, "lista_spesa.html");
            File.WriteAllText(path, html);

            MessageBox.Show($"File HTML salvato sul Desktop:\r\n{path}", "Salvato", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        // prende solo il nome della ricetta
        private static string ExtractRecipeName(string recipe)
        {
            var idx = recipe.IndexOf('.');
            if (idx <= 0) return recipe.Trim();
            return recipe.Substring(0, idx).Trim();
        }

        //serve per estrarre la lista degli ingredienti da una ricetta, analizzando la stringa della ricetta e cercando la sezione "Ingredienti:".
        // используется для извлечения списка ингредиентов из рецепта, анализируя строку рецепта и ищя секцию "Ingredienti:".
        private static List<string> ExtractIngredients(string recipe)
        {
            var startKey = "Ingredienti:";
            var prepKey = "Preparazione:";
            var si = recipe.IndexOf(startKey, StringComparison.OrdinalIgnoreCase);
            if (si < 0) return new List<string>();
            si += startKey.Length;
            var ei = recipe.IndexOf(prepKey, si, StringComparison.OrdinalIgnoreCase);
            string ingPart;
            if (ei < 0)
                ingPart = recipe.Substring(si);
            else
                ingPart = recipe.Substring(si, ei - si);

            return SplitAndClean(ingPart, ',');
        }

        //serve per analizzare il testo inserito nella TextBox della dispensa, dividendo gli ingredienti in base a virgole, punti e virgola o nuove righe, e pulendo eventuali spazi.
        // используется для разбора текста, введенного в TextBox кладовой; разделяет ингредиенты по запятым, точкам с запятой или новым строкам и очищает пробелы.
        private static List<string> ParsePantry(string text)
        {
            return SplitAndClean(text, ',', '\n', '\r');
        }

        // serve per dividere una stringa in base a delimitatori specificati (come virgole, punti e virgola o nuove righe) e pulire gli elementi risultanti rimuovendo spazi vuoti.
        // используется для разбиения строки по указанным разделителям (например, запятые, точки с запятой или новые строки) и очистки полученных элементов от лишних пробелов.
        private static List<string> SplitAndClean(string text, params char[] separators)
        {
            if (string.IsNullOrWhiteSpace(text)) return new List<string>();
            return text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim().TrimEnd('.'))
                .Where(p => !string.IsNullOrEmpty(p))
                .ToList();
        }

        private static string? BuildHtml(string name, List<string> ingredients, List<string> pantry, List<string> missing)
        {
            // Cerca il file template.html nella cartella dell'eseguibile.
            // Ищет файл template.html в папке исполняемого файла.
            // Questo file viene utilizzato come modello per generare il file HTML finale con i dati della ricetta.
            // Этот файл используется как шаблон для генерации итогового HTML-файла с данными рецепта.
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var templatePath = Path.Combine(baseDir, "template.html");

            if (!File.Exists(templatePath))
            {
                return null; // template mancante
                // шаблон отсутствует
            }

            string template;
            try
            {
                template = File.ReadAllText(templatePath);
            }
            catch
            {
                return null; // errore lettura
                // ошибка при чтении
            }

            // Funzione semplice per costruire una lista HTML dagli ingredienti.
            // Простая функция для построения HTML-списка из ингредиентов.
            // Ogni elemento della lista viene codificato in HTML
            // Каждый элемент списка кодируется в HTML для предотвращения проблем с безопасностью.
            static string BuildListHtml(List<string> items)
            {
                if (items == null || items.Count == 0)
                    return "<p>(nessuno)</p>";
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("<ul>");
                foreach (var it in items)
                {
                    sb.AppendLine($"  <li>{System.Net.WebUtility.HtmlEncode(it)}</li>");
                }
                sb.AppendLine("</ul>");
                return sb.ToString();
            }

            //serve per sostituire i segnaposto nel template HTML con i dati reali della ricetta, come il nome, gli ingredienti richiesti, quelli presenti in dispensa e quelli mancanti.
            // используется для замены плейсхолдеров в шаблоне HTML на реальные данные рецепта: название, требуемые ингредиенты, имеющиеся в кладовой и отсутствующие.
            var ingHtml = BuildListHtml(ingredients);
            var pantryHtml = BuildListHtml(pantry);
            var missingHtml = (missing != null && missing.Count > 0) ? BuildListHtml(missing) : "<p>(nulla da comprare)</p>";

            // Sostituisci i segnaposto nel template
            template = template.Replace("{{NAME}}", System.Net.WebUtility.HtmlEncode(name ?? string.Empty));
            template = template.Replace("{{INGREDIENTS}}", ingHtml);
            template = template.Replace("{{PANTRY}}", pantryHtml);
            template = template.Replace("{{MISSING}}", missingHtml);

            return template;
        }

        // serve per generare un testo di riepilogo che mostra il nome della ricetta, gli ingredienti richiesti, quelli presenti in dispensa e quelli mancanti, formattato in modo leggibile per l'utente.
        // используется для формирования сводного текста, показывающего название рецепта, требуемые ингредиенты, имеющиеся в кладовой и отсутствующие, отформатированного удобно для пользователя.
        private void tbPantry_TextChanged(object? sender, EventArgs e)
        {
            // Aggiorna la visualizzazione dei dati e il testo del risultato.
            // Обновляет отображение данных и текст результата.
        }


    }
}
