# WinForms + SqLite + EntityFramework

Zde bude tutorial na připojení WinForm s databází SQLite. Zatím jen pár postřehů.



Nejdříve se vytvoří nový projekt.

Potom se přes NuGet package manager přidá `System.Data.SQLite`.&#x20;

{% hint style="danger" %}
Pozor, nesplést si `System.Data.SQLite`s `Microsoft.Data.Sqlite`.
{% endhint %}

Pro ADO.NET již stačí používat:

```csharp
      using (var conn = new System.Data.SQLite.SQLiteConnection("data source=R:\\urls.sqlite"))
      {
        conn.Open();

        var cmd = new SQLiteCommand("select * from link", conn);

        var rs = cmd.ExecuteReader();
        while (rs.Read())
        {
          Console.WriteLine("dudla!");
        }
      }
```

Pro Entity framework nejdříve specifikovat App.config:

```markup
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <configSections>
    <!-- For more information on Entity Framework configuration, visit http://go.microsoft.com/fwlink/?LinkID=237468 -->
    <section name="entityFramework" type="System.Data.Entity.Internal.ConfigFile.EntityFrameworkSection, EntityFramework, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" requirePermission="false"/>
  </configSections>
  <startup>
    <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.6.1"/>
  </startup>
  <entityFramework>
    <providers>
      <!--<provider invariantName="System.Data.SqlClient" type="System.Data.Entity.SqlServer.SqlProviderServices, EntityFramework.SqlServer"/>-->
      <provider invariantName="System.Data.SQLite" type="System.Data.SQLite.EF6.SQLiteProviderServices, System.Data.SQLite.EF6"/>
    </providers>
  </entityFramework>
  <connectionStrings>
    <add name="sqLite" connectionString="data source=r:\urls.sqlite" providerName="System.Data.SQLite.EF6"/>
  </connectionStrings>
  <system.data>
    <DbProviderFactories>
      <remove invariant="System.Data.SQLite.EF6"/>
      <add name="SQLite Data Provider (Entity Framework 6)" invariant="System.Data.SQLite.EF6" description=".NET Framework Data Provider for SQLite (Entity Framework 6)" type="System.Data.SQLite.EF6.SQLiteProviderFactory, System.Data.SQLite.EF6"/>
      <remove invariant="System.Data.SQLite"/>
      <add name="SQLite Data Provider" invariant="System.Data.SQLite" description=".NET Framework Data Provider for SQLite" type="System.Data.SQLite.SQLiteFactory, System.Data.SQLite"/>
    </DbProviderFactories>
  </system.data>
</configuration>
```

Pak udělat třídy atd:

{% tabs %}
{% tab title="" %}

{% endtab %}

{% tab title="Entity" %}
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDelete962934
{
  [Table("Link")]
  public class Link
  {
    [Key]
    public int LinkId { get; set; }
    public string Title { get; set; }
    public string Url { get; set; }

  }
}

```
{% endtab %}

{% tab title="DbContext" %}
```csharp
using System.Data.Entity;

namespace ToDelete962934
{
  public class LinkDbContext : DbContext
  {
    public LinkDbContext() : base("sqLite")
    {
      Database.SetInitializer<LinkDbContext>(null);
      Database.CommandTimeout = 10;
    }

    public DbSet<Link> Links { get; set; }
  }
}

```
{% endtab %}
{% endtabs %}

A pak stačí to jen použít:

```markup
      LinkDbContext db = new LinkDbContext();

      var links = db.Links;
      int cnt = links.Count();
```
