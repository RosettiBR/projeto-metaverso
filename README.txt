# Projeto Final: Meu Primeiro Ambiente VR - Pátio a Céu Aberto

**Desenvolvedor:** Matheus Rosetti Lopes  
**LinkedIn:** [Matheus Rosetti Lopes](https://www.linkedin.com/in/matheus-rosetti-lopes-7a8471373)

---

Este projeto é uma experiência em Realidade Virtual desenvolvida como avaliação final do curso Web 3.0 | Residência em TIC 29. O cenário simula um pavilhão de arte a céu aberto, focado em relaxamento e imersão. O ambiente foi construído com texturas de natureza, formações rochosas, árvores, luminárias e um céu (skybox) configurado com iluminação de fim de tarde (Golden Hour). Além da exploração do cenário, o projeto conta com esculturas históricas (a Vênus de Milo e o busto de Tutankâmon) que reagem à presença do usuário, trazendo vida e interatividade ao ambiente.

## Contexto e Objetivos
O objetivo deste ambiente é atuar como um museu virtual imersivo a céu aberto [2]. O problema que ele resolve no contexto do Metaverso é a democratização e o acesso à cultura e educação, oferecendo um espaço onde os usuários podem explorar a história da arte de forma orgânica. A interação principal consiste em um sistema de "balões de texto" no estilo caixas de diálogo de jogos RPG: quando o jogador entra na área de proximidade da estátua (usando *Triggers* invisíveis), uma interface 3D flutuante surge com uma animação suave, revelando a história da obra. Ao se afastar, o balão se recolhe.

## Processo de Criação e Dificuldades
Durante o desenvolvimento do projeto, enfrentei e solucionei diversos desafios técnicos, alinhando a física e as animações [3]:
* **Movimentação e Câmera no PC:** A integração inicial do Meta SDK causou conflitos com os scripts nativos de movimento e câmera no teclado/mouse, resultando no bloqueio da visão e comportamento de "fantasma" sem colisão com o cenário. A solução foi ajustar o *Active Input Handling* nas configurações do Unity para unificar os sistemas, além de focar o uso de um `CharacterController` simples ao invés de *Rigidbodies* estáticos nas pedras, evitando sobrecarga de processamento.
* **Animação da Interface (UI Canvas em World Space):** Para dar o efeito *pop-up* às caixas de texto das estátuas, utilizei o sistema de Máquina de Estados (*Animator*) do Unity. O principal desafio foi que a animação cortava ou entrava em loop assim que o jogo começava. O problema foi resolvido configurando a escala nativa do objeto para zero e criando um *Empty State* (Estado Vazio chamado "Escondido") como transição padrão no Animator.
* **Conflito de Escalas Relativas na Hierarquia:** Como o balão da Vênus e do Tutankâmon precisavam de tamanhos finais diferentes, usar a mesma animação de mudança de tamanho em ambos gerava distorções catastróficas nas medidas. A solução elegante foi utilizar o conceito de "Transformações Relativas": criei objetos pais invisíveis (`Ajuste_Tamanho`) que determinavam a escala limite de cada estátua, enquanto a animação do *Animator* operava puramente entre `0` e `1` (0% a 100%), permitindo reutilizar o mesmo cérebro de animação em qualquer obra do cenário.

## Requisitos e Configuração Técnica
- **Desenvolvido na versão do Unity:** 6000.3.13f1 [4].
- Meta XR SDK instalado e configurado corretamente no projeto.
- *Build Settings* preparados e otimizados para a plataforma Android (Meta Quest) [5].
- *XR Plugin Management* ativado com suporte configurado para Oculus [5].

## Instruções Básicas de Uso
1. Faça o clone ou baixe este repositório para o seu computador.
2. Adicione o projeto através do Unity Hub e abra-o na versão 6000.3.13f1 do Unity.
3. Na aba *Project*, navegue até a pasta `Assets` e abra a Scene principal do pavilhão.
4. Clique no botão "Play" no topo do Unity. Conforme as regras do projeto, a movimentação inicial está configurada para testes diretos no PC (via WASD e Mouse). Não é obrigatório o uso do óculos VR para visualizar as interações. Caminhe até as esculturas para ativar a leitura das obras!

## Organização do Repositório
Para manter o projeto limpo, performático e sem gargalos de download, este repositório contém apenas as três pastas essenciais exigidas para a avaliação [6, 7]:
- `/Assets`: Contém os modelos 3D, texturas, materiais, *skybox*, arquivos de animação, o script `PainelProximidade.cs` comentado e a hierarquia da cena.
- `/Packages`: Pacotes de dependências estruturais do Unity e do Meta SDK.