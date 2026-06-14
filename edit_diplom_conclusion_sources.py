from copy import deepcopy
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import shutil
import tempfile

from lxml import etree


SRC = Path(r"D:\projects\GazProm\alekseeva_diplom_source.docm")
OUT = Path(r"D:\projects\GazProm\alekseeva_diplom_edited.docm")

W_NS = "http://schemas.openxmlformats.org/wordprocessingml/2006/main"
NS = {"w": W_NS}


conclusion = [
    "В ходе дипломного проектирования был разработан программный продукт — настольное приложение GazProm для предприятия «Феодосийское УЭГХ ГУП РК Крымгазсети». Приложение предназначено для автоматизации внутренних учетных процессов организации, связанных с ведением данных о сотрудниках, потребителях газа, пропусках и поставках. Разработка выполнена с учетом требований к оформлению выпускной квалификационной работы и технического задания на создание автоматизированной системы [1], [2].",
    "В процессе выполнения проекта были использованы материалы по проектированию информационных систем, разработке настольных приложений, работе с базами данных и обеспечению информационной безопасности. В качестве основных средств разработки применялись язык C#, платформа .NET, технология Windows Forms и локальная база данных SQLite [5], [6], [7], [8]. Для подключения приложения к базе данных использовалась библиотека System.Data.SQLite [9].",
    "В аналитической части была рассмотрена деятельность предприятия, его техническое и программное обеспечение, особенности локальной инфраструктуры и необходимость автоматизации учетных операций. Также были изучены существующие программные решения, применяемые для учета сотрудников, потребителей и поставок, после чего была обоснована целесообразность разработки специализированного приложения под задачи организации.",
    "В проектной части были определены функциональные и нефункциональные требования к программному продукту, разработана структура приложения, описана база данных, подготовлены логические и физические схемы, а также представлены основные модули системы. В приложении реализованы авторизация пользователя, работа со списком сотрудников, учет потребителей газа, фиксация пропусков и отсутствий, учет поставок газа и отображение статистической информации.",
    "Для хранения данных была использована локальная база SQLite, включающая таблицы users, stuff, miss, clients и supplies. Такая структура позволяет хранить учетные данные в одном файле, обеспечивает простоту эксплуатации приложения и удобство резервного копирования [8]. Для снижения рисков SQL-инъекций и некорректной обработки данных в приложении применяются параметризованные SQL-запросы, что соответствует общим рекомендациям по защите программного обеспечения [12].",
    "В рамках разработки также были рассмотрены вопросы информационной безопасности. В приложении предусмотрена авторизация пользователей, хранение паролей в хешированном виде и ограничение доступа к основным разделам системы. При анализе возможных уязвимостей были учтены риски недостаточного контроля доступа, небезопасного хранения данных и отсутствия резервного копирования [13], [14].",
    "По результатам тестирования было установлено, что разработанное приложение выполняет основные функции корректно: пользователь может авторизоваться, просматривать, добавлять, редактировать и удалять учетные записи, работать с данными сотрудников, потребителей, пропусков и поставок. Также проверена корректность сохранения данных в базе SQLite и отображения статистики на главной форме.",
    "В экономической части была рассчитана себестоимость разработки программного продукта и проведено сравнение с программными продуктами конкурентов. По результатам сравнения разработанная система превосходит аналоги по техническому уровню на 6,18%, а по экономическому уровню на 9,21%, что подтверждает целесообразность ее применения на предприятии.",
    "Раздел охраны труда был подготовлен с учетом действующих требований пожарной безопасности, охраны труда и профилактики производственного травматизма. При рассмотрении данных вопросов использовались нормативные документы, регулирующие требования к пожарной безопасности, условиям труда, обучению работников и специальной оценке условий труда [16], [17], [18], [19].",
    "Таким образом, цель дипломного проекта достигнута. Разработанное настольное приложение GazProm является законченным программным продуктом, который может применяться для автоматизации учетных процессов предприятия «Феодосийское УЭГХ ГУП РК Крымгазсети». В дальнейшем система может быть расширена за счет добавления ролей пользователей, формирования отчетов, резервного копирования средствами приложения и размещения базы данных на локальном сервере предприятия.",
]

sources = [
    "[1] ГОСТ 7.32-2017. Система стандартов по информации, библиотечному и издательскому делу. Отчет о научно-исследовательской работе. Структура и правила оформления.",
    "[2] ГОСТ 34.602-89. Информационная технология. Комплекс стандартов на автоматизированные системы. Техническое задание на создание автоматизированной системы.",
    "[3] РД 50-34.698-90. Автоматизированные системы. Требования к содержанию документов.",
    "[4] ГОСТ 19.101-77. Единая система программной документации. Виды программ и программных документов.",
    "[5] Документация Microsoft: C# language documentation. [Электронный ресурс]. URL: https://learn.microsoft.com/ru-ru/dotnet/csharp/",
    "[6] Документация Microsoft: .NET documentation. [Электронный ресурс]. URL: https://learn.microsoft.com/ru-ru/dotnet/",
    "[7] Документация Microsoft: Windows Forms for .NET. [Электронный ресурс]. URL: https://learn.microsoft.com/ru-ru/dotnet/desktop/winforms/",
    "[8] SQLite Documentation. [Электронный ресурс]. URL: https://www.sqlite.org/docs.html",
    "[9] System.Data.SQLite Documentation. [Электронный ресурс]. URL: https://system.data.sqlite.org/",
    "[10] Документация Microsoft: Visual Studio documentation. [Электронный ресурс]. URL: https://learn.microsoft.com/ru-ru/visualstudio/windows/",
    "[11] DBeaver Documentation. [Электронный ресурс]. URL: https://dbeaver.com/docs/dbeaver/",
    "[12] CWE-89: Improper Neutralization of Special Elements used in an SQL Command ('SQL Injection'). [Электронный ресурс]. URL: https://cwe.mitre.org/data/definitions/89.html",
    "[13] CWE-862: Missing Authorization. [Электронный ресурс]. URL: https://cwe.mitre.org/data/definitions/862.html",
    "[14] CWE-922: Insecure Storage of Sensitive Information. [Электронный ресурс]. URL: https://cwe.mitre.org/data/definitions/922.html",
    "[15] ISO/IEC 25010: Systems and software engineering — Systems and software Quality Requirements and Evaluation (SQuaRE) — System and software quality models.",
    "[16] Федеральный закон от 22.07.2008 № 123-ФЗ «Технический регламент о требованиях пожарной безопасности».",
    "[17] Трудовой кодекс Российской Федерации. Статья 214. Обязанности работодателя в области охраны труда.",
    "[18] Федеральный закон от 28.12.2013 № 426-ФЗ «О специальной оценке условий труда».",
    "[19] Постановление Правительства РФ от 24.12.2021 № 2464 «О порядке обучения по охране труда и проверки знания требований охраны труда».",
]


def paragraph_text(paragraph):
    return "".join(paragraph.xpath(".//w:t/text()", namespaces=NS)).strip()


def set_paragraph_text(paragraph, text):
    for node in paragraph.xpath(".//w:r | .//w:hyperlink | .//w:fldSimple", namespaces=NS):
        parent = node.getparent()
        if parent is not None:
            parent.remove(node)
    run = etree.SubElement(paragraph, f"{{{W_NS}}}r")
    t = etree.SubElement(run, f"{{{W_NS}}}t")
    t.set("{http://www.w3.org/XML/1998/namespace}space", "preserve")
    t.text = text


def make_para(text, template):
    p = etree.Element(f"{{{W_NS}}}p")
    ppr = template.find(f"{{{W_NS}}}pPr")
    if ppr is not None:
        p.append(deepcopy(ppr))
    set_paragraph_text(p, text)
    return p


with ZipFile(SRC, "r") as zin:
    document_xml = zin.read("word/document.xml")
    names = zin.namelist()
    files = {name: zin.read(name) for name in names}

root = etree.fromstring(document_xml)
body = root.find(f"{{{W_NS}}}body")
paragraphs = body.findall(f"{{{W_NS}}}p")

texts = [paragraph_text(p) for p in paragraphs]

conclusion_heading_idx = next(i for i, t in enumerate(texts) if t == "ЗАКЛЮЧЕНИЕ")
sources_heading_idx = next(i for i, t in enumerate(texts) if t == "СПИСОК ИСПОЛЬЗУЕМЫХ ИСТОЧНИКОВ")
appendix_idx = next(i for i, t in enumerate(texts) if t.startswith("ПРИЛОЖЕНИЕ А"))

conclusion_template = paragraphs[conclusion_heading_idx + 3]
source_template = paragraphs[sources_heading_idx + 3]

new_nodes = []
for idx, p in enumerate(paragraphs):
    if conclusion_heading_idx < idx < sources_heading_idx:
        if idx == conclusion_heading_idx + 1:
            for item in conclusion:
                new_nodes.append(make_para(item, conclusion_template))
            # Keep a blank paragraph before the source heading.
            new_nodes.append(make_para("", conclusion_template))
        continue
    if sources_heading_idx < idx < appendix_idx:
        if idx == sources_heading_idx + 1:
            for item in sources:
                new_nodes.append(make_para(item, source_template))
            new_nodes.append(make_para("", source_template))
        continue
    new_nodes.append(p)

sect_pr = body.find(f"{{{W_NS}}}sectPr")
for child in list(body):
    body.remove(child)
for node in new_nodes:
    body.append(node)
if sect_pr is not None and sect_pr.getparent() is None:
    body.append(sect_pr)

files["word/document.xml"] = etree.tostring(root, xml_declaration=True, encoding="UTF-8", standalone="yes")

with ZipFile(OUT, "w", ZIP_DEFLATED) as zout:
    for name in names:
        zout.writestr(name, files[name])

print(OUT)
