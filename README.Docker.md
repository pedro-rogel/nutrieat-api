# Executar a API com Docker Compose

Use o Docker Desktop com containers Linux e Docker Compose 2.30 ou superior. Execute os comandos na raiz do repositorio.

O `Dockerfile` define como compilar e montar a imagem. O `compose.yaml` usa esse Dockerfile e configura a porta e as variaveis de ambiente da API. O banco continua no Supabase.

## Configuracao local

No PowerShell, copie o modelo de configuracao:

```powershell
Copy-Item .env.docker.example .env.docker
```

Edite `.env.docker` com a conexao do Supabase e um segredo JWT aleatorio de pelo menos 32 bytes. Use os valores de host, porta e usuario fornecidos pelo painel do seu projeto Supabase. Os valores do exemplo sao apenas marcadores e precisam ser substituidos. O Compose usa `format: raw` para preservar os valores, inclusive caracteres `$` presentes em senhas. Nao coloque aspas adicionais em torno dos valores.

O arquivo local `.env.docker` esta ignorado pelo Git. Os arquivos `appsettings*.json` e `.env*` nao entram no contexto de build: as configuracoes sao fornecidas ao iniciar o container. Se precisar de outras configuracoes presentes nos seus arquivos JSON, adicione-as ao arquivo de ambiente usando `__` para separar secoes.

## Iniciar

```powershell
docker compose up --build
```

A imagem compila a aplicacao em Linux com o SDK .NET 10. A imagem final contem o runtime ASP.NET Core 10 e executa a API como usuario sem privilegios de root.

Para executar em segundo plano:

```powershell
docker compose up -d --build
```

Abra http://localhost:5220/swagger no navegador do Windows. O ambiente `Development` do exemplo habilita o Swagger. A porta fica publicada somente no localhost do Windows.

A aplicacao acessa o banco durante a inicializacao para conferir/criar a role `Admin`, conforme o `Program.cs` atual. Por isso, a conexao precisa estar correta e o banco acessivel para o container iniciar. O Dockerfile nao executa migrations.

## Logs e encerramento

Para acompanhar os logs:

```powershell
docker compose logs -f api
```

Para parar e remover os containers e a rede criados pelo Compose:

```powershell
docker compose down
```

Ao alterar o codigo, execute `docker compose up -d --build` novamente. O Compose recompila a imagem e recria o container quando necessario. Este Dockerfile publica a aplicacao; ele nao executa `dotnet watch`.

Para validar a configuracao sem exibir os valores das variaveis de ambiente:

```powershell
docker compose config --quiet
```

Para outros ambientes, configure o ambiente e o HTTPS no host/proxy conforme sua implantacao. O exemplo acima usa HTTP para desenvolvimento local.
