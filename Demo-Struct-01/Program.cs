using Demo_Struct_01;

Email formateurEmail;
formateurEmail.username = "samuel.legrain";
formateurEmail.domain = "bstorm.be";

Console.WriteLine($"{formateurEmail.username}@{formateurEmail.domain}");
Console.WriteLine(formateurEmail.username + "@" + formateurEmail.domain);

Email studentEmail;
studentEmail.username = "j.doe";
studentEmail.domain = "stag.technofuturtic.education";

Console.WriteLine($"{studentEmail.username}@{studentEmail.domain}");