# **Lista de exercícios — Programação Orientada a Objetos com C#**

## **Exercício 01 — Central de Controle de Drones**

**Contexto**

Uma empresa de entregas utiliza drones para transportar encomendas. Você deverá desenvolver um sistema para controlar os equipamentos disponíveis.

**Classe obrigatória:** `Drone`

Atributos:

* Código de identificação.
* Modelo.
* Capacidade máxima de carga em kg.
* Nível de bateria.
* Status (Disponível, Em operação ou Em manutenção).
* Quantidade de entregas realizadas.

**Menu do sistema:**

```text
========== CENTRAL DE DRONES ==========

[1] Cadastrar drone
[2] Listar drones
[3] Pesquisar drone por código
[4] Iniciar operação de entrega
[5] Recarregar bateria
[6] Enviar drone para manutenção
[7] Exibir drones com bateria baixa
[8] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Cadastrar até 10 drones.
2. Pesquisar um drone pelo código de identificação.
3. Não permitir iniciar uma entrega se a bateria estiver abaixo de 30%.
4. Não permitir iniciar uma operação com drone em manutenção.
5. Ao realizar uma entrega, diminuir 30% da bateria.
6. Aumentar o contador de entregas realizadas.
7. Listar os drones que possuem bateria inferior a 20%.

**Exemplos de dados e objetos (`Drone`):**

| Código | Modelo | Capacidade (kg) | Bateria (%) | Status | Entregas realizadas | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- |
| `DRN-01` | DJI Matrice 300 | 2.7 | 85 | Disponível | 12 | Pode iniciar entrega (vai para 55% e 13 entregas). |
| `DRN-02` | Wingcopter 198 | 5.0 | 15 | Disponível | 4 | Aparece em "bateria baixa" (< 20%) e bloqueia entrega (< 30%). |
| `DRN-03` | Parrot ANAFI | 1.2 | 60 | Em manutenção | 7 | Bloqueia entrega por status. |

```csharp
var drones = new List<Drone>
{
    new Drone("DRN-01", "DJI Matrice 300", 2.7, 85, "Disponível", 12),
    new Drone("DRN-02", "Wingcopter 198", 5.0, 15, "Disponível", 4),
    new Drone("DRN-03", "Parrot ANAFI", 1.2, 60, "Em manutenção", 7)
};

```

---

## **Exercício 02 — Estação de Monitoramento Climático**

**Contexto**

Uma estação meteorológica possui diversos sensores espalhados pela região. O sistema deverá armazenar e analisar as medições realizadas.

**Classe obrigatória:** `SensorClimatico`

Atributos:

* Código do sensor.
* Nome da região.
* Temperatura atual.
* Umidade do ar.
* Velocidade do vento.
* Status do sensor.

**Menu do sistema:**

```text
======= MONITORAMENTO CLIMÁTICO =======

[1] Registrar sensor
[2] Listar sensores
[3] Registrar nova medição
[4] Pesquisar sensor por código
[5] Exibir temperaturas acima de 35°C
[6] Exibir regiões com baixa umidade
[7] Identificar maior temperatura registrada
[8] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Permitir cadastrar até 15 sensores.
2. Registrar novas medições para cada sensor.
3. Identificar regiões com temperatura superior a 35°C.
4. Identificar regiões com umidade inferior a 30%.
5. Encontrar o sensor com a maior temperatura.
6. Calcular a média de temperatura de todos os sensores ativos.
7. Impedir medições em sensores desativados.

**Exemplos de dados e objetos (`SensorClimatico`):**

| Código | Região | Temperatura (°C) | Umidade (%) | Vento (km/h) | Status | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- |
| `SEN-01` | Sertão Central | 37.8 | 24 | 18.5 | Ativo | Entra em > 35°C, < 30% umidade e média dos ativos. |
| `SEN-02` | Litoral Sul | 29.4 | 78 | 26.0 | Ativo | Entra na média dos ativos; fora dos alertas. |
| `SEN-03` | Serra Alta | 19.0 | 65 | 9.2 | Desativado | Bloqueia nova medição; não entra na média dos ativos. |

```csharp
var sensores = new List<SensorClimatico>
{
    new SensorClimatico("SEN-01", "Sertão Central", 37.8, 24, 18.5, "Ativo"),
    new SensorClimatico("SEN-02", "Litoral Sul", 29.4, 78, 26.0, "Ativo"),
    new SensorClimatico("SEN-03", "Serra Alta", 19.0, 65, 9.2, "Desativado")
};

```

---

## **Exercício 03 — Gerenciador de Expedições Arqueológicas**

**Contexto**

Uma equipe de arqueólogos realiza expedições para encontrar artefatos históricos. Você deverá desenvolver um sistema para controlar os objetos encontrados.

**Classe obrigatória:** `Artefato`

Atributos:

* Código do artefato.
* Nome.
* Local onde foi encontrado.
* Ano estimado de origem.
* Categoria.
* Nível de importância histórica (1 a 5).

**Menu do sistema:**

```text
======= EXPEDIÇÕES ARQUEOLÓGICAS =======

[1] Registrar artefato
[2] Listar artefatos
[3] Pesquisar por código
[4] Pesquisar por categoria
[5] Exibir artefatos mais antigos
[6] Ordenar por importância histórica
[7] Exibir artefatos de um local
[8] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Armazenar até 20 artefatos.
2. Pesquisar artefatos por código.
3. Permitir pesquisa por categoria.
4. Identificar o artefato de origem mais antiga.
5. Ordenar os artefatos por importância histórica.
6. Filtrar os artefatos encontrados em determinada região.
7. Não permitir códigos duplicados.

**Exemplos de dados e objetos (`Artefato`):**

| Código | Nome | Local | Ano estimado | Categoria | Importância (1–5) | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- |
| `ART-01` | Ânfora de Terracota | Vale do Nilo | -1200 | Cerâmica | 4 | Busca por categoria "Cerâmica" e filtro por local. |
| `ART-02` | Estela de Pedra | Planalto de Gizé | -2500 | Escultura | 5 | Mais antigo da lista e topo na ordenação por importância. |
| `ART-03` | Moeda de Denário | Ruínas de Éfeso | 117 | Numismática | 3 | Teste de código duplicado ao tentar cadastrar `ART-01` de novo. |

```csharp
var artefatos = new List<Artefato>
{
    new Artefato("ART-01", "Ânfora de Terracota", "Vale do Nilo", -1200, "Cerâmica", 4),
    new Artefato("ART-02", "Estela de Pedra", "Planalto de Gizé", -2500, "Escultura", 5),
    new Artefato("ART-03", "Moeda de Denário", "Ruínas de Éfeso", 117, "Numismática", 3)
};

```

---

## **Exercício 04 — Central de Gerenciamento de Energia**

Uma cidade utiliza diferentes fontes de energia para abastecer seus bairros. O sistema deverá monitorar a produção e o consumo energético.

**Classe obrigatória:** `UnidadeEnergetica`

Atributos:

* Código.
* Nome da unidade.
* Tipo de energia.
* Capacidade máxima de produção.
* Produção atual.
* Consumo atual.

**Menu do sistema:**

```text
======= CENTRAL DE ENERGIA =======

[1] Cadastrar unidade energética
[2] Listar unidades
[3] Atualizar produção
[4] Atualizar consumo
[5] Consultar saldo energético
[6] Identificar unidades sobrecarregadas
[7] Exibir maior produtora de energia
[8] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Cadastrar até 10 unidades.
2. Atualizar a produção energética.
3. Atualizar o consumo energético.
4. Calcular o saldo de energia de cada unidade.
5. Identificar unidades cujo consumo supera a produção.
6. Identificar unidades que ultrapassaram 90% da capacidade.
7. Encontrar a unidade com maior produção.

**Exemplos de dados e objetos (`UnidadeEnergetica`):**

| Código | Nome da unidade | Tipo | Cap. máxima (MW) | Produção (MW) | Consumo (MW) | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- |
| `ENE-01` | Usina Solar Norte | Solar | 200 | 190 | 150 | > 90% da capacidade (95%); saldo positivo (+40 MW). |
| `ENE-02` | Parque Eólico Sul | Eólica | 150 | 110 | 135 | Consumo supera produção (déficit de -25 MW). |
| `ENE-03` | Hidroelétrica Rio Azul | Hidrelétrica | 500 | 420 | 300 | Maior produtora atual; saldo +120 MW. |

```csharp
var unidades = new List<UnidadeEnergetica>
{
    new UnidadeEnergetica("ENE-01", "Usina Solar Norte", "Solar", 200, 190, 150),
    new UnidadeEnergetica("ENE-02", "Parque Eólico Sul", "Eólica", 150, 110, 135),
    new UnidadeEnergetica("ENE-03", "Hidroelétrica Rio Azul", "Hidrelétrica", 500, 420, 300)
};

```

---

## **Exercício 05 — Sistema de Gerenciamento de Criaturas Fantásticas**

Um centro de pesquisas fantásticas está catalogando criaturas encontradas em diferentes dimensões. Você deverá desenvolver um sistema para controlar essas criaturas.

**Classe obrigatória:** `Criatura`

Atributos:

* Código.
* Nome.
* Espécie.
* Nível de poder.
* Idade.
* Habitat.
* Estado de saúde.

**Menu do sistema:**

```text
======= ENCICLOPÉDIA FANTÁSTICA =======

[1] Cadastrar criatura
[2] Listar criaturas
[3] Pesquisar criatura
[4] Atualizar estado de saúde
[5] Alimentar criatura
[6] Exibir criaturas por habitat
[7] Ordenar por nível de poder
[8] Excluir criatura
[9] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Cadastrar até 20 criaturas.
2. Pesquisar por código.
3. Atualizar o estado de saúde.
4. Implementar alimentação, aumentando o nível de energia da criatura.
5. Listar criaturas por habitat.
6. Ordenar por nível de poder.
7. Permitir excluir criaturas cadastradas.
8. Não permitir alimentar criaturas que estejam em estado crítico.

**Exemplos de dados e objetos (`Criatura`):**

| Código | Nome | Espécie | Nível de poder | Idade | Habitat | Estado de saúde | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `CRI-01` | Ignis | Dragão de Cobalto | 950 | 340 | Vulcão de Basalto | Saudável | Pode ser alimentada; topo na ordenação por poder. |
| `CRI-02` | Sylph | Fênix do Crepúsculo | 780 | 1200 | Floresta Etérea | Crítico | Bloqueia alimentação por estado crítico. |
| `CRI-03` | Nereu | Leviatã de Cristal | 610 | 85 | Abismo Luminescente | Estável | Filtro por habitat e teste de exclusão. |

```csharp
var criaturas = new List<Criatura>
{
    new Criatura("CRI-01", "Ignis", "Dragão de Cobalto", 950, 340, "Vulcão de Basalto", "Saudável"),
    new Criatura("CRI-02", "Sylph", "Fênix do Crepúsculo", 780, 1200, "Floresta Etérea", "Crítico"),
    new Criatura("CRI-03", "Nereu", "Leviatã de Cristal", 610, 85, "Abismo Luminescente", "Estável")
};

```

*(Nota: como o requisito 4 pede aumento do nível de energia ao alimentar, vale incluir uma propriedade `Energia` — por exemplo, `int` de `0` a `100` — na classe `Criatura` ou no método `Alimentar()`.)*


# **Nível 2 — POO intermediária**

## **Exercício 06 — Gerenciador de Equipamentos de Exploração**

Uma organização científica possui diversos equipamentos utilizados em missões de exploração. Cada equipamento possui características e regras próprias de utilização.

**Classes obrigatórias:**

* `Equipamento` (classe base).
* `EquipamentoTerrestre`.
* `EquipamentoAquatico`.
* `EquipamentoAereo`.

**Atributos da classe `Equipamento`:**

* Código.
* Nome.
* Fabricante.
* Estado de conservação.
* Disponibilidade.

**Atributos específicos:**

* `EquipamentoTerrestre`: tipo de terreno e autonomia.
* `EquipamentoAquatico`: profundidade máxima e resistência à pressão.
* `EquipamentoAereo`: altitude máxima e autonomia de voo.

**Menu do sistema:**

```text
======= EQUIPAMENTOS DE EXPLORAÇÃO =======

[1] Cadastrar equipamento terrestre
[2] Cadastrar equipamento aquático
[3] Cadastrar equipamento aéreo
[4] Listar todos os equipamentos
[5] Pesquisar equipamento
[6] Liberar equipamento para missão
[7] Devolver equipamento
[8] Exibir equipamentos indisponíveis
[9] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Criar uma classe base `Equipamento`.
2. Utilizar herança para criar os três tipos de equipamentos.
3. Utilizar construtores para inicializar os atributos.
4. Proteger os atributos utilizando encapsulamento.
5. Não permitir liberar um equipamento que já esteja em missão.
6. Criar um método `ExibirDetalhes()` nas classes.
7. Sobrescrever esse método para apresentar informações específicas de cada equipamento.

**Exemplos de dados e objetos (`Equipamento`):**

| Código | Tipo | Nome | Fabricante | Conservação | Disponível | Atributos específicos | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `EQ-01` | Terrestre | Rover Duna X1 | TerraLab | Bom | Sim | Terreno: Deserto; Autonomia: 140 km | Pode ser liberado; ao devolver, fica disponível de novo. |
| `EQ-02` | Aquático | Submersível Abismo | OceanoTech | Ótimo | Não | Profundidade: 2500 m; Pressão: 250 atm | Bloqueia liberação por já estar em missão. |
| `EQ-03` | Aéreo | VANT Estratos | SkySurvey | Regular | Sim | Altitude: 4200 m; Voo: 6 h | Aparece na listagem geral e exibe detalhes próprios. |

```csharp
var equipamentos = new List<Equipamento>
{
    new EquipamentoTerrestre("EQ-01", "Rover Duna X1", "TerraLab", "Bom", true, "Deserto", 140),
    new EquipamentoAquatico("EQ-02", "Submersível Abismo", "OceanoTech", "Ótimo", false, 2500, 250),
    new EquipamentoAereo("EQ-03", "VANT Estratos", "SkySurvey", "Regular", true, 4200, 6)
};

```

---

## **Exercício 07 — Plataforma de Competições de Robôs**

Uma organização promove campeonatos de robôs com diferentes especialidades. Cada robô possui atributos próprios e uma forma diferente de competir.

**Classes obrigatórias:**

* `Robo` (classe abstrata).
* `RoboCombate`.
* `RoboCorrida`.
* `RoboResgate`.

**Atributos da classe `Robo`:**

* Identificação.
* Nome.
* Fabricante.
* Energia.
* Pontuação.

**Atributos específicos:**

* `RoboCombate`: força e resistência.
* `RoboCorrida`: velocidade máxima.
* `RoboResgate`: capacidade de carga e alcance de operação.

**Menu do sistema:**

```text
======= CAMPEONATO DE ROBÔS =======

[1] Cadastrar robô de combate
[2] Cadastrar robô de corrida
[3] Cadastrar robô de resgate
[4] Listar competidores
[5] Executar competição
[6] Recuperar energia dos robôs
[7] Exibir classificação
[8] Pesquisar robô
[9] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. A classe `Robo` deverá ser abstrata.
2. Criar um método abstrato `Competir()`.
3. Cada tipo de robô deverá implementar sua própria competição.
4. O método deverá retornar a pontuação obtida.
5. Cada competição deverá consumir energia.
6. Não permitir competição com energia insuficiente.
7. Exibir a classificação dos robôs em ordem decrescente de pontuação.
8. Utilizar uma coleção de referências do tipo `Robo` para armazenar os diferentes tipos de robôs.

**Exemplos de dados e objetos (`Robo`):**

| ID | Tipo | Nome | Fabricante | Energia | Pontos | Atributos específicos | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `RBO-01` | Combate | Titã MK-IV | FerroForge | 80 | 45 | Força: 90; Resistência: 85 | Compete, consome energia e soma pontos. |
| `RBO-02` | Corrida | Flash-X | VeloxBot | 15 | 60 | Velocidade máx.: 120 km/h | Bloqueia competição por energia insuficiente. |
| `RBO-03` | Resgate | Atlas-S | SafeMech | 100 | 30 | Carga: 75 kg; Alcance: 500 m | Entra no ranking; recupera energia após uso. |

```csharp
var competidores = new List<Robo>
{
    new RoboCombate("RBO-01", "Titã MK-IV", "FerroForge", 80, 45, 90, 85),
    new RoboCorrida("RBO-02", "Flash-X", "VeloxBot", 15, 60, 120),
    new RoboResgate("RBO-03", "Atlas-S", "SafeMech", 100, 30, 75, 500)
};

```

---

## **Exercício 08 — Sistema de Contratação de Serviços Digitais**

Uma plataforma oferece serviços digitais de diferentes profissionais. Cada profissional possui uma especialidade, um valor de serviço e uma forma própria de calcular o preço final.

**Classes obrigatórias:**

* `Servico` (classe abstrata).
* `ServicoDesign`.
* `ServicoProgramacao`.
* `ServicoConsultoria`.

**Atributos da classe `Servico`:**

* Código.
* Nome do profissional.
* Descrição.
* Valor base.
* Prazo de entrega.

**Regras específicas:**

* `ServicoDesign`: cobrar um adicional conforme a quantidade de telas produzidas.
* `ServicoProgramacao`: cobrar conforme a quantidade de horas de desenvolvimento.
* `ServicoConsultoria`: cobrar conforme a quantidade de sessões.

**Menu do sistema:**

```text
======= PLATAFORMA DE SERVIÇOS =======

[1] Cadastrar serviço de design
[2] Cadastrar serviço de programação
[3] Cadastrar serviço de consultoria
[4] Listar serviços
[5] Calcular preço de um serviço
[6] Pesquisar serviço por código
[7] Exibir serviços por prazo
[8] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Criar uma classe abstrata `Servico`.
2. Implementar o método abstrato `CalcularPreco()`.
3. Cada serviço deverá possuir sua própria regra de cálculo.
4. Utilizar encapsulamento para impedir valores negativos.
5. Armazenar todos os serviços em uma única lista.
6. Exibir o valor calculado de cada serviço.
7. Ordenar os serviços pelo prazo de entrega.

**Exemplos de dados e objetos (`Servico`):**

| Código | Tipo | Profissional | Descrição | Valor base (R$) | Prazo (dias) | Parâmetro específico | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `SRV-01` | Design | Marina Lima | UI App de Saúde | 1200 | 14 | 18 telas | Calcula base + adicional por tela. |
| `SRV-02` | Programação | Rafael Costa | API de Pagamentos | 2500 | 21 | 40 horas | Calcula base + custo por hora. |
| `SRV-03` | Consultoria | Carla Nunes | Arquitetura Cloud | 900 | 7 | 5 sessões | Fica em 1º ao ordenar por prazo; calcula por sessão. |

```csharp
var servicos = new List<Servico>
{
    new ServicoDesign("SRV-01", "Marina Lima", "UI App de Saúde", 1200m, 14, 18),
    new ServicoProgramacao("SRV-02", "Rafael Costa", "API de Pagamentos", 2500m, 21, 40),
    new ServicoConsultoria("SRV-03", "Carla Nunes", "Arquitetura Cloud", 900m, 7, 5)
};

```

---

## **Exercício 09 — Sistema de Controle de Missões Científicas**

**Contexto**

Uma agência científica organiza missões de pesquisa em diferentes ambientes. Para realizar uma missão, é necessário selecionar pesquisadores com habilidades específicas.

**Classes obrigatórias:**

* `Pesquisador`.
* `Missao`.
* `Especialidade` (enum).

**Atributos da classe `Pesquisador`:**

* Matrícula.
* Nome.
* Especialidade.
* Nível de experiência.
* Disponibilidade.

**Atributos da classe `Missao`:**

* Código.
* Nome.
* Local de exploração.
* Nível de dificuldade.
* Lista de pesquisadores participantes.
* Status da missão.

**Menu do sistema:**

```text
======= CENTRAL DE MISSÕES =======

[1] Cadastrar pesquisador
[2] Criar missão
[3] Listar pesquisadores
[4] Listar missões
[5] Adicionar pesquisador à missão
[6] Remover pesquisador da missão
[7] Iniciar missão
[8] Finalizar missão
[9] Consultar equipe de uma missão
[10] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Cada missão deverá possuir sua própria lista de pesquisadores.
2. Um pesquisador não poderá participar de duas missões simultaneamente.
3. Cada missão deverá exigir uma quantidade mínima de participantes.
4. Uma missão somente poderá começar se possuir pesquisadores disponíveis.
5. Pesquisadores deverão ter especialidades específicas.
6. Utilizar `enum` para representar especialidades e status.
7. Criar métodos para adicionar e remover pesquisadores de uma missão.

**Exemplos de dados e objetos (`Pesquisador` e `Missao`):**

| Matrícula | Nome | Especialidade | Experiência | Disponível |
| --- | --- | --- | --- | --- |
| `MAT-01` | Dra. Helena Rocha | Geologia | 8 | Sim |
| `MAT-02` | Dr. Lucas Mendes | Biologia | 5 | Sim |
| `MAT-03` | Eng. Sofia Prado | Engenharia | 10 | Não |

| Código | Nome | Local | Dificuldade | Mín. equipe | Status | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- |
| `MIS-01` | Expedição Vulcânica | Ilha de São Jorge | Alta | 2 | Planejada | Adiciona `MAT-01` e `MAT-02`; bloqueia início se abaixo do mínimo. |
| `MIS-02` | Recifes Profundos | Arquipélago de Fernando | Média | 1 | EmAndamento | Bloqueia adicionar `MAT-03` se indisponível ou já alocado. |

```csharp
var pesquisadores = new List<Pesquisador>
{
    new Pesquisador("MAT-01", "Dra. Helena Rocha", Especialidade.Geologia, 8, true),
    new Pesquisador("MAT-02", "Dr. Lucas Mendes", Especialidade.Biologia, 5, true),
    new Pesquisador("MAT-03", "Eng. Sofia Prado", Especialidade.Engenharia, 10, false)
};

var missoes = new List<Missao>
{
    new Missao("MIS-01", "Expedição Vulcânica", "Ilha de São Jorge", 4, 2, StatusMissao.Planejada),
    new Missao("MIS-02", "Recifes Profundos", "Arquipélago de Fernando", 3, 1, StatusMissao.EmAndamento)
};

```

---

## **Exercício 10 — Central de Distribuição de Recursos**

Uma central de distribuição recebe solicitações de diferentes regiões. Os recursos devem ser organizados e enviados de acordo com a ordem de chegada e a prioridade.

**Classes obrigatórias:**

* `Recurso`.
* `Solicitacao`.
* `CentralDistribuicao`.

**Atributos da classe `Recurso`:**

* Código.
* Nome.
* Quantidade disponível.
* Categoria.

**Atributos da classe `Solicitacao`:**

* Código.
* Região solicitante.
* Recurso solicitado.
* Quantidade solicitada.
* Prioridade.

**Menu do sistema:**

```text
======= CENTRAL DE DISTRIBUIÇÃO =======

[1] Cadastrar recurso
[2] Registrar solicitação
[3] Listar recursos
[4] Listar solicitações
[5] Processar próxima solicitação
[6] Consultar estoque
[7] Exibir solicitações pendentes
[8] Cancelar solicitação
[9] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Utilizar uma fila (`Queue<Solicitacao>`) para armazenar solicitações.
2. Processar as solicitações respeitando a ordem de chegada.
3. Não permitir atender solicitações sem estoque suficiente.
4. Atualizar automaticamente o estoque após uma distribuição.
5. Permitir cancelar solicitações que ainda não foram processadas.
6. Criar uma classe responsável pelo gerenciamento da distribuição.
7. Exibir o histórico de solicitações atendidas.

**Exemplos de dados e objetos (`Recurso` e `Solicitacao`):**

| Código | Nome | Quantidade | Categoria |
| --- | --- | --- | --- |
| `REC-01` | Kit Médico | 50 | Saúde |
| `REC-02` | Água Potável (fardo) | 120 | Abastecimento |
| `REC-03` | Gerador Portátil | 8 | Energia |

| Código | Região | Recurso | Qtd. solicitada | Prioridade | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- |
| `SOL-01` | Zona Norte | `REC-01` | 20 | Alta | Atende na fila, reduz estoque para 30 e vai ao histórico. |
| `SOL-02` | Vale Verde | `REC-03` | 15 | Urgente | Sem estoque suficiente (8 < 15); bloqueia atendimento. |
| `SOL-03` | Costa Leste | `REC-02` | 30 | Média | Boa para testar cancelamento antes do `Dequeue()`. |

```csharp
var recursos = new List<Recurso>
{
    new Recurso("REC-01", "Kit Médico", 50, "Saúde"),
    new Recurso("REC-02", "Água Potável (fardo)", 120, "Abastecimento"),
    new Recurso("REC-03", "Gerador Portátil", 8, "Energia")
};

var central = new CentralDistribuicao();
central.RegistrarSolicitacao(new Solicitacao("SOL-01", "Zona Norte", recursos[0], 20, Prioridade.Alta));
central.RegistrarSolicitacao(new Solicitacao("SOL-02", "Vale Verde", recursos[2], 15, Prioridade.Urgente));
central.RegistrarSolicitacao(new Solicitacao("SOL-03", "Costa Leste", recursos[1], 30, Prioridade.Media));

```

# **Nível 3 — POO avançada e integração de conceitos**

## **Exercício 11 — Sistema de Gerenciamento de Inteligências Artificiais**

Uma empresa desenvolve diferentes inteligências artificiais para executar tarefas específicas. Algumas analisam dados, outras identificam imagens e outras automatizam processos.

**Classes e interfaces obrigatórias:**

* `InteligenciaArtificial` (classe abstrata).
* `IAAnalitica`.
* `IAVisual`.
* `IAAutomacao`.
* `IExecutavel` (interface).

**Atributos da classe `InteligenciaArtificial`:**

* Código.
* Nome.
* Versão.
* Consumo de processamento.
* Status de funcionamento.

**Comportamentos específicos:**

* `IAAnalitica`: analisar conjuntos de dados.
* `IAVisual`: identificar elementos em imagens.
* `IAAutomacao`: executar tarefas automatizadas.
* `IExecutavel`: definir um contrato para iniciar e interromper a execução.

**Menu do sistema:**

```text
======= GERENCIADOR DE IA =======

[1] Cadastrar IA analítica
[2] Cadastrar IA visual
[3] Cadastrar IA de automação
[4] Listar inteligências artificiais
[5] Executar inteligência artificial
[6] Interromper execução
[7] Consultar consumo de processamento
[8] Exibir IAs em funcionamento
[9] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Criar uma classe abstrata para representar as inteligências artificiais.
2. Utilizar uma interface `IExecutavel`.
3. Cada IA deverá implementar seu próprio comportamento.
4. Impedir a execução de uma IA que esteja desligada ou indisponível.
5. Controlar o consumo de processamento.
6. Não permitir ultrapassar o limite de processamento da empresa.
7. Armazenar diferentes tipos de IA em uma única coleção.
8. Utilizar polimorfismo para executar os diferentes comportamentos.

**Exemplos de dados e objetos (`InteligenciaArtificial`):**

| Código | Tipo | Nome | Versão | Consumo (CPU) | Status | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- |
| `IA-01` | Analítica | DataPulse | 3.2 | 25 | EmExecucao | Entra no cálculo de consumo e em "em funcionamento". |
| `IA-02` | Visual | VisionScan | 2.4 | 40 | Desligada | Pode iniciar se couber no limite da empresa (ex.: 100 CPU). |
| `IA-03` | Automação | FlowBot | 1.9 | 50 | Indisponivel | Bloqueia execução por status; estoura limite se somada a 25 + 40. |

```csharp
var ias = new List<InteligenciaArtificial>
{
    new IAAnalitica("IA-01", "DataPulse", "3.2", 25, StatusIA.EmExecucao),
    new IAVisual("IA-02", "VisionScan", "2.4", 40, StatusIA.Desligada),
    new IAAutomacao("IA-03", "FlowBot", "1.9", 50, StatusIA.Indisponivel)
};

```

---

## **Exercício 12 — Sistema de Investigação de Incidentes Digitais**

**Contexto**

Uma equipe de segurança digital investiga incidentes registrados em uma rede. Cada investigação possui evidências que precisam ser armazenadas, analisadas e organizadas.

**Classes obrigatórias:**

* `Investigacao`.
* `Evidencia`.
* `Analista`.
* `Relatorio`.

**Atributos da classe `Evidencia`:**

* Código.
* Descrição.
* Tipo de evidência.
* Nível de relevância.
* Data de coleta.
* Estado da análise.

**Menu do sistema:**

```text
======= INVESTIGAÇÃO DIGITAL =======

[1] Criar investigação
[2] Cadastrar evidência
[3] Listar investigações
[4] Adicionar evidência à investigação
[5] Analisar próxima evidência
[6] Consultar evidências pendentes
[7] Gerar relatório
[8] Consultar histórico de análises
[9] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Cada investigação deverá possuir uma coleção de evidências.
2. Utilizar uma pilha (`Stack<Evidencia>`) para registrar evidências que aguardam análise, considerando a última evidência recebida como a próxima a ser analisada.
3. Criar um histórico das evidências analisadas.
4. Permitir que analistas sejam associados às investigações.
5. Impedir que uma evidência seja analisada duas vezes.
6. Criar um método para gerar relatórios com a quantidade de evidências analisadas e pendentes.
7. Utilizar tratamento de exceções para entradas inválidas.

**Exemplos de dados e objetos (`Analista`, `Evidencia` e `Investigacao`):**

| Matrícula | Nome | Especialidade |
| --- | --- | --- |
| `ANA-01` | Camila Torres | Forense de Memória |
| `ANA-02` | Diego Ramos | Resposta a Incidentes |

| Código | Descrição | Tipo | Relevância | Data de coleta | Estado | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- |
| `EV-01` | Log de firewall externo | Log | 3 | 2026-12-28 | Pendente | Entra primeiro na pilha (`Push`). |
| `EV-02` | Dump de memória RAM | Memória | 5 | 2026-12-29 | Pendente | Fica no topo; é a próxima a ser analisada (`Pop`). |
| `EV-03` | Hash de binário suspeito | Malware | 4 | 2026-12-29 | Analisada | Já analisada; bloqueia reanálise duplicada. |

```csharp
var analistas = new List<Analista>
{
    new Analista("ANA-01", "Camila Torres", "Forense de Memória"),
    new Analista("ANA-02", "Diego Ramos", "Resposta a Incidentes")
};

var evidencias = new List<Evidencia>
{
    new Evidencia("EV-01", "Log de firewall externo", "Log", 3, new DateTime(2026, 12, 28), EstadoAnalise.Pendente),
    new Evidencia("EV-02", "Dump de memória RAM", "Memória", 5, new DateTime(2026, 12, 29), EstadoAnalise.Pendente),
    new Evidencia("EV-03", "Hash de binário suspeito", "Malware", 4, new DateTime(2026, 12, 29), EstadoAnalise.Analisada)
};

var investigacao = new Investigacao("INV-2026-09", "Exfiltração em Servidor Web", analistas[0]);
investigacao.AdicionarEvidencia(evidencias[0]);
investigacao.AdicionarEvidencia(evidencias[1]);

```

---

## **Exercício 13 — Plataforma de Gerenciamento de Eventos Imersivos**

Uma plataforma organiza eventos em ambientes virtuais. Existem diferentes tipos de eventos, participantes, inscrições e limites de capacidade.

**Classes e interfaces obrigatórias:**

* `Evento` (classe abstrata).
* `EventoPalestra`.
* `EventoCompeticao`.
* `EventoExposicao`.
* `Participante`.
* `IInscricao`.

**Atributos da classe `Evento`:**

* Código.
* Nome.
* Data.
* Capacidade máxima.
* Lista de participantes.
* Status.

**Regras específicas:**

* `EventoPalestra`: possuir duração e palestrante.
* `EventoCompeticao`: possuir modalidade e premiação.
* `EventoExposicao`: possuir quantidade de obras ou apresentações.

**Menu do sistema:**

```text
======= EVENTOS IMERSIVOS =======

[1] Cadastrar evento
[2] Cadastrar participante
[3] Inscrever participante
[4] Cancelar inscrição
[5] Listar eventos
[6] Listar participantes de um evento
[7] Exibir eventos lotados
[8] Calcular ocupação dos eventos
[9] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Criar uma classe abstrata `Evento`.
2. Utilizar herança para os diferentes tipos de eventos.
3. Criar uma interface `IInscricao`.
4. Cada evento deverá possuir sua própria lista de participantes.
5. Não permitir inscrições acima da capacidade máxima.
6. Impedir inscrições duplicadas no mesmo evento.
7. Permitir que um participante esteja inscrito em vários eventos.
8. Calcular a porcentagem de ocupação de cada evento.
9. Ordenar eventos pela quantidade de participantes.

**Exemplos de dados e objetos (`Participante` e `Evento`):**

| ID | Nome | E-mail |
| --- | --- | --- |
| `PAR-01` | Bruno Alves | bruno@vrhub.io |
| `PAR-02` | Larissa Melo | larissa@vrhub.io |
| `PAR-03` | Thiago Reis | thiago@vrhub.io |

| Código | Tipo | Nome | Data | Cap. máx. | Status | Parâmetro específico | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `EVT-01` | Palestra | Arquitetura XR | 2027-02-10 | 2 | Aberto | 90 min / Prof. André Silva | Testa lotação (100%) e bloqueio de duplicidade. |
| `EVT-02` | Competição | Arena VR | 2027-02-14 | 50 | Aberto | eSports / R$ 10.000 | Permite múltiplas inscrições do mesmo participante. |
| `EVT-03` | Exposição | Museu Neon | 2027-02-20 | 30 | Encerrado | 45 obras | Ocupação 0%; útil para testar ordenação. |

```csharp
var participantes = new List<Participante>
{
    new Participante("PAR-01", "Bruno Alves", "bruno@vrhub.io"),
    new Participante("PAR-02", "Larissa Melo", "larissa@vrhub.io"),
    new Participante("PAR-03", "Thiago Reis", "thiago@vrhub.io")
};

var eventos = new List<Evento>
{
    new EventoPalestra("EVT-01", "Arquitetura XR", new DateTime(2027, 2, 10), 2, StatusEvento.Aberto, 90, "Prof. André Silva"),
    new EventoCompeticao("EVT-02", "Arena VR", new DateTime(2027, 2, 14), 50, StatusEvento.Aberto, "eSports", 10000m),
    new EventoExposicao("EVT-03", "Museu Neon", new DateTime(2027, 2, 20), 30, StatusEvento.Encerrado, 45)
};

```

---

## **Exercício 14 — Sistema de Administração de Colônias Subterrâneas**

Após uma catástrofe ambiental, diferentes colônias foram construídas no subsolo. Cada colônia precisa administrar moradores, setores, recursos e infraestrutura para sobreviver.

**Classes e interfaces obrigatórias:**

* `Colonia`.
* `Morador`.
* `Setor`.
* `Recurso`.
* `Construcao`.
* `IManutencao`.

**Atributos da classe `Colonia`:**

* Código.
* Nome.
* Capacidade populacional.
* Lista de moradores.
* Lista de setores.
* Estoque de recursos.

**Atributos da classe `Morador`:**

* Identificação.
* Nome.
* Idade.
* Profissão.
* Nível de saúde.

**Menu do sistema:**

```text
======= ADMINISTRAÇÃO DE COLÔNIAS =======

[1] Criar colônia
[2] Cadastrar morador
[3] Criar setor
[4] Distribuir moradores
[5] Cadastrar recurso
[6] Consumir recurso
[7] Construir infraestrutura
[8] Realizar manutenção
[9] Exibir situação da colônia
[10] Gerar relatório de sobrevivência
[11] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Uma colônia deverá possuir vários setores.
2. Cada setor deverá possuir moradores associados.
3. O estoque de recursos deverá ser administrado pela própria colônia.
4. Não permitir cadastrar moradores acima da capacidade populacional.
5. Permitir consumir recursos de acordo com a necessidade dos setores.
6. Implementar a interface `IManutencao` para construções que necessitam de manutenção.
7. Impedir a construção de infraestrutura quando não houver recursos suficientes.
8. Criar um indicador de sobrevivência baseado em recursos, população e condições da infraestrutura.
9. Gerar relatórios com a situação geral da colônia.

**Exemplos de dados e objetos (`Colonia`, `Morador`, `Setor`, `Recurso` e `Construcao`):**

| ID | Morador | Idade | Profissão | Saúde |
| --- | --- | --- | --- | --- |
| `MOR-01` | Otávio Neves | 34 | Engenheiro Hidráulico | 95 |
| `MOR-02` | Beatriz Luz | 29 | Médica | 100 |
| `MOR-03` | Samuel Dias | 41 | Técnico Agrícola | 72 |

| Código | Setor | Recurso | Qtd. | Construção | Integridade | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- |
| `SET-01` | Hidroponia | Água | 300 | Estufa Subterrânea | 80 | Consome água e testa manutenção (`IManutencao`). |
| `SET-02` | Enfermaria | Oxigênio | 180 | Unidade Médica | 95 | Recebe `MOR-02` e entra no indicador de sobrevivência. |

```csharp
var colonia = new Colonia("COL-01", "Éden Profundo", capacidadePopulacional: 2);

var moradores = new List<Morador>
{
    new Morador("MOR-01", "Otávio Neves", 34, "Engenheiro Hidráulico", 95),
    new Morador("MOR-02", "Beatriz Luz", 29, "Médica", 100),
    new Morador("MOR-03", "Samuel Dias", 41, "Técnico Agrícola", 72) // Bloqueia por capacidade = 2
};

var setorHidroponia = new Setor("SET-01", "Hidroponia");
var setorEnfermaria = new Setor("SET-02", "Enfermaria");

colonia.AdicionarRecurso(new Recurso("REC-AG", "Água", 300, "Essencial"));
colonia.AdicionarRecurso(new Recurso("REC-OX", "Oxigênio", 180, "Essencial"));

var estufa = new Construcao("CST-01", "Estufa Subterrânea", integridade: 80);

```

---

## **Exercício 15 — Plataforma de Gerenciamento de Operações Interplanetárias**

Uma organização interplanetária administra diferentes planetas, naves, tripulações e missões espaciais. O sistema deverá controlar toda a operação e garantir que as missões sejam executadas corretamente.

Projeto final

**Classes e interfaces obrigatórias:**

* `Planeta`.
* `Nave` (classe abstrata).
* `NaveExploracao`.
* `NaveTransporte`.
* `NaveCombate`.
* `Tripulante`.
* `Missao`.
* `Recurso`.
* `IOperacional`.

**Atributos da classe `Planeta`:**

* Código.
* Nome.
* Tipo de ambiente.
* Quantidade de recursos disponíveis.
* Nível de habitabilidade.

**Atributos da classe `Nave`:**

* Código.
* Nome.
* Capacidade.
* Combustível.
* Integridade.
* Lista de tripulantes.

**Regras específicas das naves:**

* `NaveExploracao`: realiza pesquisas e mapeamentos.
* `NaveTransporte`: transporta recursos e tripulantes.
* `NaveCombate`: realiza operações de defesa.

**Menu do sistema:**

```text
======= OPERAÇÕES INTERPLANETÁRIAS =======

[1] Cadastrar planeta
[2] Cadastrar nave
[3] Cadastrar tripulante
[4] Cadastrar missão
[5] Adicionar tripulante à nave
[6] Adicionar nave à missão
[7] Executar missão
[8] Consultar situação das naves
[9] Consultar recursos dos planetas
[10] Exibir histórico de missões
[11] Exibir relatório geral
[12] Sair

Escolha uma opção:

```

**Requisitos obrigatórios:**

1. Criar uma classe abstrata `Nave`.
2. Criar três tipos de naves utilizando herança.
3. Implementar a interface `IOperacional`.
4. Cada tipo de nave deverá executar uma operação específica.
5. Cada nave deverá possuir uma lista de tripulantes.
6. Cada missão deverá possuir um planeta de destino e uma ou mais naves.
7. Não permitir iniciar uma missão sem combustível suficiente.
8. Não permitir tripulantes indisponíveis em uma missão.
9. Controlar o consumo de recursos durante as missões.
10. Registrar o histórico de todas as missões executadas.
11. Implementar tratamento de exceções.
12. Criar relatórios estatísticos sobre as operações realizadas.
13. Ordenar naves por integridade e missões por data.
14. Utilizar diferentes estruturas de dados conforme a necessidade.

**Exemplos de dados e objetos (`Planeta`, `Nave`, `Tripulante` e `Missao`):**

| Código | Planeta | Ambiente | Recursos | Habitabilidade |
| --- | --- | --- | --- | --- |
| `PLN-01` | Kepler-452b | Rochoso | 1200 | 88 |
| `PLN-02` | Kryos-IV | Glacial | 400 | 35 |

| Código | Tipo | Nave | Capacidade | Combustível | Integridade | Cenário de teste sugerido |
| --- | --- | --- | --- | --- | --- | --- |
| `NAV-01` | Exploração | Horizonte I | 6 | 90 | 96 | Executa mapeamento e entra no topo de integridade. |
| `NAV-02` | Transporte | Cargueiro Arca | 20 | 15 | 82 | Bloqueia missão por combustível insuficiente. |
| `NAV-03` | Combate | Égide Solar | 4 | 75 | 70 | Executa defesa e testa ordenação por integridade. |

| Matrícula | Tripulante | Cargo | Disponível |
| --- | --- | --- | --- |
| `TRP-01` | Cap. Marina Vaz | Comandante | Sim |
| `TRP-02` | Ten. Arthur Reis | Piloto | Sim |
| `TRP-03` | Dra. Nina Paiva | Xenobióloga | Não |

```csharp
var planetas = new List<Planeta>
{
    new Planeta("PLN-01", "Kepler-452b", "Rochoso", 1200, 88),
    new Planeta("PLN-02", "Kryos-IV", "Glacial", 400, 35)
};

var naves = new List<Nave>
{
    new NaveExploracao("NAV-01", "Horizonte I", 6, 90, 96),
    new NaveTransporte("NAV-02", "Cargueiro Arca", 20, 15, 82),
    new NaveCombate("NAV-03", "Égide Solar", 4, 75, 70)
};

var tripulantes = new List<Tripulante>
{
    new Tripulante("TRP-01", "Cap. Marina Vaz", "Comandante", true),
    new Tripulante("TRP-02", "Ten. Arthur Reis", "Piloto", true),
    new Tripulante("TRP-03", "Dra. Nina Paiva", "Xenobióloga", false)
};

var missao = new Missao("MIS-SP-01", "Mapeamento Orbital", planetas[0], new DateTime(2027, 5, 12));
missao.AdicionarNave(naves[0]);

```