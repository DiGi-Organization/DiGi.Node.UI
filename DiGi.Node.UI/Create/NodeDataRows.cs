using DiGi.Node.UI.Classes;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace DiGi.Node.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the rows of the table "About this machine's data" (17 §4.1), the same the web shows. The periods of jobs and of the activity are the defaults of <see cref="DiGi.Node.Create.NodeSettingDefinitions()"/>.
        /// </summary>
        /// <returns>The rows, the last one saying what is never collected.</returns>
        public static List<NodeDataRow> NodeDataRows()
        {
            List<DiGi.Node.Classes.NodeSettingDefinition> nodeSettingDefinitions = DiGi.Node.Create.NodeSettingDefinitions();

            string jobDays = string.Format(CultureInfo.InvariantCulture, "{0} days", nodeSettingDefinitions.First(x => x.Key == "retention.jobDays").DefaultValue);
            string eventDays = string.Format(CultureInfo.InvariantCulture, "{0} days", nodeSettingDefinitions.First(x => x.Key == "retention.eventDays").DefaultValue);

            return
            [
                new NodeDataRow("Machine name and display name", "The tray", "You; members see the display name", "While paired, then 30 days"),
                new NodeDataRow("Specification (processor, memory, graphics, free disk, battery, speed)", "The tray", "You; members, without OS and country, and the AI models you or they use", "While paired"),
                new NodeDataRow("Current processor use and free memory", "The tray", "You, and the AI models you use", "Only the last value"),
                new NodeDataRow("Country of the machine's IP address (never the address itself)", "The server", "You only", "While paired"),
                new NodeDataRow("Job inputs, results and logs", "Your jobs", "You. On a shared machine its owner could read them at the machine", jobDays),
                new NodeDataRow("What each job used: memory, processor time, running time, data sent and received", "The tray", "You; the operator only as a percentile per script, without names", "With the job"),
                new NodeDataRow("Your saved setups: name, script, parameters, machine", "You", "You, and the AI models you use", "Until you delete them"),
                new NodeDataRow("What each job read, produced and stored", "The server; the tray's broker once it exists", "You", "With the job"),
                new NodeDataRow("The activity feed", "The server", "You", eventDays),
                new NodeDataRow("Your own AI models: service, model name, the encrypted key and its last four characters, the time of adding, the last use and the last test", "You", "You, without the key", "Until you remove the model or the account"),
                new NodeDataRow("How many messages and tokens you used with the assistants per day", "The web server", "You; the operator", "90 days"),
                new NodeDataRow("The record of your own scripts: when one was saved or run, its name and hashes, and the machine, never the source", "The server", "You; the operator", "1 year"),
                new NodeDataRow("Machine names, owners, states, job times and error types", "The server", "The operator too, on its status page. It shows no inputs, results or logs, but whoever runs the database could read them there", "As above"),
                new NodeDataRow("Your e-mail address, name and the text of a message, once mail is on", "Your account", "You; the e-mail provider", "The record of a message 90 days, without its text"),
                new NodeDataRow("Never collected: serial numbers, MAC addresses, disk ids, user names, installed software, files outside the job folder", "\u2014", "\u2014", "\u2014")
            ];
        }
    }
}
