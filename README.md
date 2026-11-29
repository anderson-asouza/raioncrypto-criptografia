# RaionCrypto – Biblioteca de Criptografia

[![.NET](https://img.shields.io/badge/.NET-11.0-blue?style=flat-square&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-6e6e6e?style=flat-square&logo=csharp&logoColor=white)]()
[![DLL](https://img.shields.io/badge/Library-DLL-blue?style=flat-square)]()
[![Architecture](https://img.shields.io/badge/Architecture-x86%20%7C%20x64-lightgrey?style=flat-square)]()

O **RaionCrypto** é um projeto desenvolvido com o objetivo de disponibilizar um mecanismo de criptografia reutilizável, de fácil integração e com diferentes possibilidades de utilização.

A solução permite utilizar as rotinas diretamente em uma aplicação ou disponibilizá-las por meio de uma biblioteca independente (DLL), possibilitando sua integração com diferentes sistemas.

Um dos principais objetivos foi desenvolver modos de criptografia que considerassem não apenas a proteção do conteúdo, mas também as características dos ambientes e das estruturas utilizadas para armazenar os dados criptografados.

Entre os requisitos considerados estão:

- **Compatibilidade de armazenamento:** possibilidade de representar o conteúdo criptografado utilizando um byte por caractere em um dos modos disponíveis.
- **Flexibilidade:** utilização das rotinas diretamente na aplicação ou por meio de DLL.
- **Reutilização:** separação do mecanismo criptográfico da aplicação cliente.
- **Compatibilidade entre aplicações:** preservação do conteúdo durante as operações de gravação, leitura e recuperação dos dados.

---

## Índice

- [1. Introdução](#1-introdução)
- [2. Modos de Criptografia](#2-modos-de-criptografia)
- [3. Biblioteca RaionCrypto](#3-biblioteca-raioncrypto)
- [4. Integração da Biblioteca com C#](#4-integração-com-c)
- [5. Gerenciamento de Memória e Interoperabilidade](#5-gerenciamento-de-memória-e-interoperabilidade)
- [6. Compatibilidade de Dados e Arquivos](#6-compatibilidade-de-dados-e-arquivos)
- [7. Tecnologias e Decisões de Implementação](#7-tecnologias-e-decisões-de-implementação)
- [8. Execução da Aplicação](#8-execução-da-aplicação)
- [9. Benefícios e Diferenciais](#9-benefícios-e-diferenciais)

---

## 1. Introdução

O projeto surgiu da necessidade de dispor de um mecanismo de criptografia que pudesse ser facilmente incorporado a diferentes aplicações, sem depender necessariamente de uma implementação específica em cada sistema.

A preocupação com a representação dos dados foi um dos pontos centrais do desenvolvimento.

Em determinadas situações, o armazenamento possui limitações quanto ao tamanho dos campos ou à quantidade de bytes utilizada por caractere. Um exemplo são campos de tamanho fixo, nos quais a utilização de dois bytes por caractere poderia comprometer a capacidade disponível.

Para atender a esse tipo de cenário, foi desenvolvido um modo de criptografia com representação de um byte por caractere, além de outros modos destinados a diferentes necessidades de utilização.

O projeto também representa uma oportunidade de demonstrar conhecimentos em desenvolvimento de bibliotecas, arquitetura de software, interoperabilidade e integração entre tecnologias.

---

## 2. Modos de Criptografia  

O RaionCrypto disponibiliza diferentes modos de operação, permitindo escolher aquele mais adequado à necessidade da aplicação. Os modos diferenciam-se tanto pelos caracteres aceitos na entrada quanto pelo conjunto de valores utilizado na representação dos dados criptografados.

- **UTF8:** aceita e processa valores de até 255 (0–255), tanto na entrada quanto na saída.
- **UTF16:** trabalha com unidades de 16 bits, aceitando e processando valores de até 65.535 (0–65.535), tanto na entrada quanto na saída.
- **Compatível:** trabalha com um conjunto limitado, selecionando caracteres compatíveis dentro da faixa de códigos 0-255, permitindo a representação de um byte por caractere.
- **Assimétrica:** modo destinado à utilização com senhas, conforme a implementação do projeto. Utiliza caracteres do modo Compatível.

A separação em modos permite atender a diferentes cenários, especialmente quando existem requisitos específicos de armazenamento e representação dos dados.

Entre os modos UTF8 e UTF16, pode ocorrer, em determinadas condições, que um conteúdo criptografado em um deles seja descriptografado utilizando o outro. Essa possibilidade depende dos valores resultantes do processamento e não representa uma compatibilidade garantida. Portanto, deve-se utilizar o mesmo modo na criptografia e na descriptografia.

**Observação:** A biblioteca não oferece suporte a caracteres Unicode suplementares representados por *surrogate pairs* (pares substitutos), que utilizam duas unidades UTF-16 para representar um único caractere, como ocorre com alguns emojis.

### 2.1 Caracteres Compatíveis

<table>
  <tr>
    <td>
      <table>
      <tr>
       <th>Caractere</th>
       <th>Decimal</th>
       <th>Hexadecimal</th>
      </tr>
        <tr><td>&nbsp;</td><td>32</td><td>20</td></tr>
        <tr><td>!</td><td>33</td><td>21</td></tr>
        <tr><td>"</td><td>34</td><td>22</td></tr>
        <tr><td>#</td><td>35</td><td>23</td></tr>
        <tr><td>$</td><td>36</td><td>24</td></tr>
        <tr><td>%</td><td>37</td><td>25</td></tr>
        <tr><td>&amp;</td><td>38</td><td>26</td></tr>
        <tr><td>'</td><td>39</td><td>27</td></tr>
        <tr><td>(</td><td>40</td><td>28</td></tr>
        <tr><td>)</td><td>41</td><td>29</td></tr>
        <tr><td>*</td><td>42</td><td>2A</td></tr>
        <tr><td>+</td><td>43</td><td>2B</td></tr>
        <tr><td>,</td><td>44</td><td>2C</td></tr>
        <tr><td>-</td><td>45</td><td>2D</td></tr>
        <tr><td>.</td><td>46</td><td>2E</td></tr>
        <tr><td>/</td><td>47</td><td>2F</td></tr>
        <tr><td>0</td><td>48</td><td>30</td></tr>
        <tr><td>1</td><td>49</td><td>31</td></tr>
        <tr><td>2</td><td>50</td><td>32</td></tr>
        <tr><td>3</td><td>51</td><td>33</td></tr>
        <tr><td>4</td><td>52</td><td>34</td></tr>
        <tr><td>5</td><td>53</td><td>35</td></tr>
        <tr><td>6</td><td>54</td><td>36</td></tr>
        <tr><td>7</td><td>55</td><td>37</td></tr>
        <tr><td>8</td><td>56</td><td>38</td></tr>
        <tr><td>9</td><td>57</td><td>39</td></tr>
        <tr><td>:</td><td>58</td><td>3A</td></tr>
        <tr><td>;</td><td>59</td><td>3B</td></tr>
        <tr><td>&lt;</td><td>60</td><td>3C</td></tr>
        <tr><td>=</td><td>61</td><td>3D</td></tr>
        <tr><td>&gt;</td><td>62</td><td>3E</td></tr>
        <tr><td>?</td><td>63</td><td>3F</td></tr>
        <tr><td>@</td><td>64</td><td>40</td></tr>
        <tr><td>A</td><td>65</td><td>41</td></tr>
        <tr><td>B</td><td>66</td><td>42</td></tr>
        <tr><td>C</td><td>67</td><td>43</td></tr>
        <tr><td>D</td><td>68</td><td>44</td></tr>
        <tr><td>E</td><td>69</td><td>45</td></tr>
        <tr><td>F</td><td>70</td><td>46</td></tr>
        <tr><td>G</td><td>71</td><td>47</td></tr>
        <tr><td>H</td><td>72</td><td>48</td></tr>
        <tr><td>I</td><td>73</td><td>49</td></tr>
        <tr><td>J</td><td>74</td><td>4A</td></tr>
        <tr><td>K</td><td>75</td><td>4B</td></tr>
        <tr><td>L</td><td>76</td><td>4C</td></tr>
        <tr><td>M</td><td>77</td><td>4D</td></tr>
        <tr><td>N</td><td>78</td><td>4E</td></tr>
        <tr><td>O</td><td>79</td><td>4F</td></tr>
        <tr><td>P</td><td>80</td><td>50</td></tr>
        <tr><td>Q</td><td>81</td><td>51</td></tr>
        <tr><td>R</td><td>82</td><td>52</td></tr>
        <tr><td>S</td><td>83</td><td>53</td></tr>
        <tr><td>T</td><td>84</td><td>54</td></tr>
        <tr><td>U</td><td>85</td><td>55</td></tr>
        <tr><td>V</td><td>86</td><td>56</td></tr>
        <tr><td>W</td><td>87</td><td>57</td></tr>
        <tr><td>X</td><td>88</td><td>58</td></tr>
        <tr><td>Y</td><td>89</td><td>59</td></tr>
        <tr><td>Z</td><td>90</td><td>5A</td></tr>
        <tr><td>[</td><td>91</td><td>5B</td></tr>
        <tr><td>\</td><td>92</td><td>5C</td></tr>
        <tr><td>]</td><td>93</td><td>5D</td></tr>
        <tr><td>^</td><td>94</td><td>5E</td></tr>        
      </table>
    </td>
    <td>
      <table>
      <tr>
       <th>Caractere</th>
       <th>Decimal</th>
       <th>Hexadecimal</th>
      </tr>
        <tr><td>_</td><td>95</td><td>5F</td></tr>
        <tr><td>`</td><td>96</td><td>60</td></tr>
        <tr><td>a</td><td>97</td><td>61</td></tr>
        <tr><td>b</td><td>98</td><td>62</td></tr>
        <tr><td>c</td><td>99</td><td>63</td></tr>
        <tr><td>d</td><td>100</td><td>64</td></tr>
        <tr><td>e</td><td>101</td><td>65</td></tr>
        <tr><td>f</td><td>102</td><td>66</td></tr>
        <tr><td>g</td><td>103</td><td>67</td></tr>
        <tr><td>h</td><td>104</td><td>68</td></tr>
        <tr><td>i</td><td>105</td><td>69</td></tr>
        <tr><td>j</td><td>106</td><td>6A</td></tr>
        <tr><td>k</td><td>107</td><td>6B</td></tr>
        <tr><td>l</td><td>108</td><td>6C</td></tr>
        <tr><td>m</td><td>109</td><td>6D</td></tr>
        <tr><td>n</td><td>110</td><td>6E</td></tr>
        <tr><td>o</td><td>111</td><td>6F</td></tr>
        <tr><td>p</td><td>112</td><td>70</td></tr>
        <tr><td>q</td><td>113</td><td>71</td></tr>
        <tr><td>r</td><td>114</td><td>72</td></tr>
        <tr><td>s</td><td>115</td><td>73</td></tr>
        <tr><td>t</td><td>116</td><td>74</td></tr>
        <tr><td>u</td><td>117</td><td>75</td></tr>
        <tr><td>v</td><td>118</td><td>76</td></tr>
        <tr><td>w</td><td>119</td><td>77</td></tr>
        <tr><td>x</td><td>120</td><td>78</td></tr>
        <tr><td>y</td><td>121</td><td>79</td></tr>
        <tr><td>z</td><td>122</td><td>7A</td></tr>
        <tr><td>{</td><td>123</td><td>7B</td></tr>
        <tr><td>|</td><td>124</td><td>7C</td></tr>
        <tr><td>}</td><td>125</td><td>7D</td></tr>
        <tr><td>~</td><td>126</td><td>7E</td></tr>
        <tr><td>¡</td><td>161</td><td>A1</td></tr>
        <tr><td>¢</td><td>162</td><td>A2</td></tr>
        <tr><td>£</td><td>163</td><td>A3</td></tr>
        <tr><td>¤</td><td>164</td><td>A4</td></tr>
        <tr><td>¥</td><td>165</td><td>A5</td></tr>
        <tr><td>¦</td><td>166</td><td>A6</td></tr>
        <tr><td>§</td><td>167</td><td>A7</td></tr>
        <tr><td>¨</td><td>168</td><td>A8</td></tr>
        <tr><td>©</td><td>169</td><td>A9</td></tr>
        <tr><td>ª</td><td>170</td><td>AA</td></tr>
        <tr><td>«</td><td>171</td><td>AB</td></tr>
        <tr><td>¬</td><td>172</td><td>AC</td></tr>
        <tr><td>®</td><td>174</td><td>AE</td></tr>
        <tr><td>¯</td><td>175</td><td>AF</td></tr>
        <tr><td>°</td><td>176</td><td>B0</td></tr>
        <tr><td>±</td><td>177</td><td>B1</td></tr>
        <tr><td>²</td><td>178</td><td>B2</td></tr>
        <tr><td>³</td><td>179</td><td>B3</td></tr>
        <tr><td>´</td><td>180</td><td>B4</td></tr>
        <tr><td>µ</td><td>181</td><td>B5</td></tr>
        <tr><td>¶</td><td>182</td><td>B6</td></tr>
        <tr><td>·</td><td>183</td><td>B7</td></tr>
        <tr><td>¸</td><td>184</td><td>B8</td></tr>
        <tr><td>¹</td><td>185</td><td>B9</td></tr>
        <tr><td>º</td><td>186</td><td>BA</td></tr>
        <tr><td>»</td><td>187</td><td>BB</td></tr>
        <tr><td>¼</td><td>188</td><td>BC</td></tr>
        <tr><td>½</td><td>189</td><td>BD</td></tr>
        <tr><td>¾</td><td>190</td><td>BE</td></tr>
        <tr><td>¿</td><td>191</td><td>BF</td></tr>
        <tr><td>À</td><td>192</td><td>C0</td></tr>        
      </table>
    </td>
    <td>
      <table>
      <tr>
       <th>Caractere</th>
       <th>Decimal</th>
       <th>Hexadecimal</th>
      </tr>        
        <tr><td>Á</td><td>193</td><td>C1</td></tr>
        <tr><td>Â</td><td>194</td><td>C2</td></tr>
        <tr><td>Ã</td><td>195</td><td>C3</td></tr>
        <tr><td>Ä</td><td>196</td><td>C4</td></tr>
        <tr><td>Å</td><td>197</td><td>C5</td></tr>
        <tr><td>Æ</td><td>198</td><td>C6</td></tr>
        <tr><td>Ç</td><td>199</td><td>C7</td></tr>
        <tr><td>È</td><td>200</td><td>C8</td></tr>
        <tr><td>É</td><td>201</td><td>C9</td></tr>
        <tr><td>Ê</td><td>202</td><td>CA</td></tr>
        <tr><td>Ë</td><td>203</td><td>CB</td></tr>
        <tr><td>Ì</td><td>204</td><td>CC</td></tr>
        <tr><td>Í</td><td>205</td><td>CD</td></tr>
        <tr><td>Î</td><td>206</td><td>CE</td></tr>
        <tr><td>Ï</td><td>207</td><td>CF</td></tr>
        <tr><td>Ð</td><td>208</td><td>D0</td></tr>
        <tr><td>Ñ</td><td>209</td><td>D1</td></tr>
        <tr><td>Ò</td><td>210</td><td>D2</td></tr>
        <tr><td>Ó</td><td>211</td><td>D3</td></tr>
        <tr><td>Ô</td><td>212</td><td>D4</td></tr>
        <tr><td>Õ</td><td>213</td><td>D5</td></tr>
        <tr><td>Ö</td><td>214</td><td>D6</td></tr>
        <tr><td>×</td><td>215</td><td>D7</td></tr>
        <tr><td>Ø</td><td>216</td><td>D8</td></tr>
        <tr><td>Ù</td><td>217</td><td>D9</td></tr>
        <tr><td>Ú</td><td>218</td><td>DA</td></tr>
        <tr><td>Û</td><td>219</td><td>DB</td></tr>
        <tr><td>Ü</td><td>220</td><td>DC</td></tr>
        <tr><td>Ý</td><td>221</td><td>DD</td></tr>
        <tr><td>Þ</td><td>222</td><td>DE</td></tr>
        <tr><td>ß</td><td>223</td><td>DF</td></tr>
        <tr><td>à</td><td>224</td><td>E0</td></tr>
        <tr><td>á</td><td>225</td><td>E1</td></tr>
        <tr><td>â</td><td>226</td><td>E2</td></tr>
        <tr><td>ã</td><td>227</td><td>E3</td></tr>
        <tr><td>ä</td><td>228</td><td>E4</td></tr>
        <tr><td>å</td><td>229</td><td>E5</td></tr>
        <tr><td>æ</td><td>230</td><td>E6</td></tr>
        <tr><td>ç</td><td>231</td><td>E7</td></tr>
        <tr><td>è</td><td>232</td><td>E8</td></tr>
        <tr><td>é</td><td>233</td><td>E9</td></tr>
        <tr><td>ê</td><td>234</td><td>EA</td></tr>
        <tr><td>ë</td><td>235</td><td>EB</td></tr>
        <tr><td>ì</td><td>236</td><td>EC</td></tr>
        <tr><td>í</td><td>237</td><td>ED</td></tr>
        <tr><td>î</td><td>238</td><td>EE</td></tr>
        <tr><td>ï</td><td>239</td><td>EF</td></tr>
        <tr><td>ð</td><td>240</td><td>F0</td></tr>
        <tr><td>ñ</td><td>241</td><td>F1</td></tr>
        <tr><td>ò</td><td>242</td><td>F2</td></tr>
        <tr><td>ó</td><td>243</td><td>F3</td></tr>
        <tr><td>ô</td><td>244</td><td>F4</td></tr>
        <tr><td>õ</td><td>245</td><td>F5</td></tr>
        <tr><td>ö</td><td>246</td><td>F6</td></tr>
        <tr><td>÷</td><td>247</td><td>F7</td></tr>
        <tr><td>ø</td><td>248</td><td>F8</td></tr>
        <tr><td>ù</td><td>249</td><td>F9</td></tr>
        <tr><td>ú</td><td>250</td><td>FA</td></tr>
        <tr><td>û</td><td>251</td><td>FB</td></tr>
        <tr><td>ü</td><td>252</td><td>FC</td></tr>
        <tr><td>ý</td><td>253</td><td>FD</td></tr>
        <tr><td>þ</td><td>254</td><td>FE</td></tr>
        <tr><td>ÿ</td><td>255</td><td>FF</td></tr>
      </table>
    </td>
  </tr>
</table>

**Observação sobre códigos ALT (Alt + código):**

Para inserir os caracteres especiais utilizando o teclado numérico do Windows, utilize o código ALT com zero à esquerda (4 dígitos). Exemplo: Alt + 0197 resulta em Å.

A utilização do código sem o zero inicial pode produzir caracteres diferentes, pois o Windows pode interpretar o valor utilizando outra página de códigos (OEM).

---

## 3. Biblioteca RaionCrypto

A disponibilização do mecanismo de criptografia por meio de DLL foi uma decisão importante para ampliar suas possibilidades de utilização.

Com essa abordagem, as rotinas criptográficas ficam independentes da interface da aplicação cliente, permitindo que outros sistemas consumam suas funcionalidades por meio das funções exportadas.

Foram disponibilizadas versões para as arquiteturas:

- **32 bits (x86)**
- **64 bits (x64)**

A comunicação com a biblioteca utiliza uma interface baseada em ponteiros para caracteres Unicode, parâmetros de entrada e retorno de resultados, mantendo um contrato definido entre a aplicação cliente e a DLL.

### 3.1 Funções da Biblioteca DLL

#### Lista das Funções

```csharp
CriptografaUTF8
DesCriptografaUTF8
CriptografaUTF16
DesCriptografaUTF16
CriptografaModoCompativel
DesCriptografaModoCompativel
CriptografiaAssimetrica
RaionCrypto_LiberarMemoria
StringParaArrayInteiro
ArrayInteiroParaString
```

#### Sintaxe das Funções

```csharp
IntPtr CriptografaUTF8(string texto, string chave, StringBuilder erro);
```

**Criptografa um texto utilizando caracteres com códigos de 0 a 255. O resultado criptografado também será representado nesse padrão.**

#### Parâmetros:
- **texto**: Texto a ser criptografado.
- **chave**: Chave utilizada no processo de criptografia.
- **erro**: Variável utilizada para receber possíveis mensagens de erro.

Retorno:  
**IntPtr** — Ponteiro para o resultado do texto criptografado.

```csharp
IntPtr DesCriptografaUTF8(string texto, string chave, StringBuilder erro);
```

**Descriptografa um texto criptografado no modo UTF8, utilizando caracteres com códigos de 0 a 255. O resultado descriptografado também será representado nesse padrão.**

#### Parâmetros:
- **texto**: Texto criptografado a ser descriptografado.
- **chave**: Chave utilizada no processo de criptografia.
- **erro**: Variável utilizada para receber possíveis mensagens de erro.

Retorno:  
**IntPtr** — Ponteiro para o resultado do texto descriptografado.

```csharp
IntPtr CriptografaUTF16(string texto, string chave, StringBuilder erro);
```

**Criptografa um texto utilizando caracteres UTF16, com códigos de caractere na faixa de 0 a 65535. O resultado criptografado também será representado nesse padrão.**

#### Parâmetros:
- **texto**: Texto a ser criptografado.
- **chave**: Chave utilizada no processo de criptografia.
- **erro**: Variável utilizada para receber possíveis mensagens de erro.

Retorno:  
**IntPtr** — Ponteiro para o resultado do texto criptografado.

```csharp
IntPtr DesCriptografaUTF16(string texto, string chave, StringBuilder erro);
```

**Descriptografa um texto criptografado no modo UTF16, com códigos de caractere na faixa de 0 a 65535. O resultado descriptografado também será representado nesse padrão.**

#### Parâmetros:
- **texto**: Texto criptografado a ser descriptografado.
- **chave**: Chave utilizada no processo de criptografia.
- **erro**: Variável utilizada para receber possíveis mensagens de erro.

Retorno:  
**IntPtr** — Ponteiro para o resultado do texto descriptografado.

```csharp
IntPtr CriptografaModoCompativel(string texto, string chave, StringBuilder erro);
```

**Criptografa um texto utilizando caracteres compatíveis dentro da faixa de códigos de 0 a 255. O resultado criptografado também seguirá esse padrão. Para saber quais caracteres são considerados compatíveis, consulte a tabela Caracteres Compatíveis.**

#### Parâmetros:
- **texto**: Texto a ser criptografado.
- **chave**: Chave utilizada no processo de criptografia.
- **erro**: Variável utilizada para receber possíveis mensagens de erro.

Retorno:  
**IntPtr** — Ponteiro para o resultado do texto criptografado.

```csharp
IntPtr DesCriptografaModoCompativel(string texto, string chave, StringBuilder erro);
```

**Descriptografa um texto criptografado no Modo Compatível.**

#### Parâmetros:
- **texto**: Texto criptografado a ser descriptografado.
- **chave**: Chave utilizada no processo de criptografia.
- **erro**: Variável utilizada para receber possíveis mensagens de erro.

Retorno:  
**IntPtr** — Ponteiro para o resultado do texto descriptografado.

```csharp
IntPtr CriptografiaAssimetrica(string texto, string chave, StringBuilder erro, ushort saidaTamanhoFixo);
```

**Criptografia não reversível, utilizada para senhas. Para validar uma senha, deve-se comparar o resultado desta função com o valor previamente armazenado. Esta função utiliza os caracteres do Modo Compatível. Consulte a tabela Caracteres Compatíveis.**

#### Parâmetros:
- **texto**: Texto a ser criptografado.
- **chave**: Chave utilizada no processo de criptografia.
- **erro**: Variável utilizada para receber possíveis mensagens de erro.
- **saidaTamanhoFixo**: Define o tamanho fixo do resultado criptografado. Quando informado 0 (zero), o tamanho da saída será igual ao tamanho da string informada no parâmetro **texto**. Por exemplo, ao informar 100, o resultado terá sempre 100 caracteres.

Retorno:  
**IntPtr** — Ponteiro para o resultado do texto criptografado.

```csharp
void RaionCrypto_LiberarMemoria(IntPtr ponteiro);
```

**Essa função deve ser utilizada para liberar a memória alocada pela própria DLL, e não ponteiros de outras origens. Isso é especialmente importante na interoperabilidade entre C# e a DLL.**

#### Parâmetros:
- **ponteiro**: Ponteiro retornado por alguma função da DLL, que deve ser liberado após a utilização do resultado.

Retorno:  
Sem retorno (`void`).

```csharp
bool StringParaArrayInteiro(string texto, [Out] ushort[] saida);
```

**Converte cada caractere da string em seu valor numérico e armazena o resultado em um array de elementos de 2 bytes, na faixa de 0 a 65535. Essa função é útil para salvar o resultado criptografado em outros formatos, como diretamente em um arquivo.**

#### Parâmetros:
- **texto**: String a ser convertida para um array numérico de 2 bytes, com valores na faixa de 0 a 65535.
- **saida**: Array numérico de 2 bytes, com valores na faixa de 0 a 65535. Deve possuir a mesma quantidade de elementos da string **texto**.

Retorno:  
**Boolean** — `true` quando a função é executada com sucesso ou `false` quando ocorre uma falha na operação.

```csharp
IntPtr ArrayInteiroParaString([In] ushort[] entrada, int tamanhoEntrada);
```

**Converte um array de elementos numéricos de 2 bytes, com valores na faixa de 0 a 65535, em uma string e retorna um ponteiro para o resultado.**

#### Parâmetros:
- **entrada**: Array numérico de 2 bytes, com valores na faixa de 0 a 65535.
- **tamanhoEntrada**: Quantidade de elementos do array que serão convertidos.

Retorno:  
**IntPtr** — Ponteiro para o resultado da conversão em texto.

---

#### 💡 Retorno de erro

Em todas as funções da biblioteca, quando ocorrer um erro, a mensagem será retornada pela variável **erro** e será composta pelo código de erro e sua descrição, separados pelo caractere `|` (pipe).

A variável **erro** deve possuir capacidade para 255 caracteres, incluindo o código, o separador `|` e a mensagem.

Para uso com a DLL, que utiliza caracteres UTF-16, o buffer deve ser definido com 256 posições de caracteres wide, sendo a última reservada para o terminador nulo (`\0`).

**Mensagens de erro:**

`0|<mensagem da exceção>`
`1|Não há informação para ser Criptografada.`
`2|Código de caractere para Chave é inválido. <caractere>`
`3|Não suporta caracteres com o código 0 (zero) Nulo.`
`4|Não suporta caracteres com o código maior que <código máximo>. <caractere>`
`5|Caractere não aceito no Modo Compatível. Código <código do caractere> não é Compatível. <caractere>`
`6|Caractere não aceito para UTF8.`

Quando não houver erro, a variável retornará uma string vazia (`""`).

### 3.2 Exemplos de uso no .NET C#

Mesma sintaxe para RaionCrypto32.dll ou RaionCrypto64.dll, nos exemplos foi utilizada a RaionCrypto64.dll.

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
private static extern IntPtr CriptografaUTF16(string texto, string chave, StringBuilder erro);
...

const string chave = "chave para criptografia";
...

string texto, retorno;
IntPtr retornoPtr = IntPtr.Zero;
StringBuilder erro = new StringBuilder(256);
...

erro.Clear();

retornoPtr = CriptografaUTF16(texto, chave, erro);

if (retornoPtr == IntPtr.Zero)
{
  Erro(erro.ToString());
  return;
}

try
{
  retorno = Marshal.PtrToStringUni(retornoPtr)!;
  // copia o conteúdo apontado pelo ponteiro retornoPtr para a string retorno gerenciada pelo .NET.
}
finally
{
  RaionCrypto_LiberarMemoria(retornoPtr); // Deve declarar com DllImport
}
```

---

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
private static extern IntPtr DesCriptografaUTF16(string texto, string chave, StringBuilder erro);
...

string texto, retorno;
IntPtr retornoPtr = IntPtr.Zero;
StringBuilder erroBuffer = new StringBuilder(256);
...

retornoPtr = DesCriptografaUTF16(
    texto,
    chave,
    erroBuffer
);

if (retornoPtr == IntPtr.Zero)
{
    Erro(erroBuffer.ToString());
    return;
}

try
{
    retorno = Marshal.PtrToStringUni(retornoPtr) ?? "";
}
finally
{
    RaionCrypto_LiberarMemoria(retornoPtr); // Deve declarar com DllImport
}
```

---

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
private static extern IntPtr CriptografaUTF8(string texto, string chave, StringBuilder erro);
...

retornoPtr = CriptografaUTF8(texto, chave, erro);

```

---

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
private static extern IntPtr DesCriptografaUTF8(string texto, string chave, StringBuilder erro);
...

retornoPtr = DesCriptografaUTF8(texto, chave, erroBuffer);
```

---

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
private static extern IntPtr CriptografaModoCompativel(string texto, string chave, StringBuilder erro);
...

retornoPtr = CriptografaModoCompativel(texto, chave, erro);

```

---

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
private static extern IntPtr DesCriptografaModoCompativel(string texto, string chave, StringBuilder erro);
...

retornoPtr = DesCriptografaModoCompativel(texto, chave, erroBuffer);
```

---

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
private static extern IntPtr CriptografiaAssimetrica(string texto, string chave, StringBuilder erro, ushort saidaTamanhoFixo);
...

const int tamanhoSenha = 200;
// Criptografa sempre gerando a saída do resultado com 200 caracteres, independente da quantidade informada para criptografar.
...

string senha, retorno;
IntPtr senhaSaidaPtr = IntPtr.Zero;
StringBuilder erroBuffer = new StringBuilder(256);
...

erroBuffer.Clear();

senhaSaidaPtr = CriptografiaAssimetrica(senha, chave, erroBuffer, tamanhoSenha);

if (senhaSaidaPtr == IntPtr.Zero)
{
    Erro(erroBuffer.ToString());
    return;
}

try
{
    retorno = Marshal.PtrToStringUni(senhaSaidaPtr)!;
}
finally
{
    RaionCrypto_LiberarMemoria(senhaSaidaPtr); // Deve declarar com DllImport
}

```

---

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall)]
private static extern void RaionCrypto_LiberarMemoria(IntPtr ponteiro);
...

IntPtr retornoPtr = IntPtr.Zero;
...

if (retornoPtr == IntPtr.Zero)
{
    ...
    return;
}

...

try
{
    ...
}
finally
{
    RaionCrypto_LiberarMemoria(retornoPtr);
}
```

---

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
private static extern bool StringParaArrayInteiro(string texto, [Out] ushort[] saida);
...

string texto;
ushort[] aInt; // Array de números inteiros de 0 a 65535
bool retorno;
...

aInt = new ushort[texto.Length];

retorno = StringParaArrayInteiro(texto, aInt);

if (!retorno)
{
    // retorno da falha
    return;
}

```

---

```csharp
[DllImport("RaionCrypto64.dll", CallingConvention = CallingConvention.StdCall)]
private static extern IntPtr ArrayInteiroParaString([In] ushort[] entrada, int tamanhoEntrada);
...

ushort[] aInt; // Array de números inteiros de 0 a 65535
IntPtr resultadoPtr;
string retorno;
...

resultadoPtr = ArrayInteiroParaString(aInt, aInt.Length);

if (resultadoPtr == IntPtr.Zero)
{
    // retorno da falha
    return;
}

try
{
    retorno = Marshal.PtrToStringUni(resultadoPtr) ?? "";
}
finally
{
    RaionCrypto_LiberarMemoria(resultadoPtr);
}

```

---

### 3.3 Exemplos de uso em Delphi

Mesma sintaxe para RaionCrypto32.dll ou RaionCrypto64.dll, nos exemplos foi utilizada a RaionCrypto64.dll.

**Declare o tipo utilizado para armazenar as mensagens de erro.**

```delphi
type
  TErroBuffer = array[0..255] of WideChar;
```  

**Declaração de todas as funções da DLL**

```delphi
function CriptografaUTF16(Texto: PWideChar; Chave: PWideChar; Erro: PWideChar): PWideChar; stdcall; external 'RaionCrypto64.dll';
function DesCriptografaUTF16(Texto: PWideChar; Chave: PWideChar; Erro: PWideChar): PWideChar; stdcall; external 'RaionCrypto64.dll';
function CriptografaUTF8(Texto: PWideChar; Chave: PWideChar; Erro: PWideChar): PWideChar; stdcall; external 'RaionCrypto64.dll';
function DesCriptografaUTF8(Texto: PWideChar; Chave: PWideChar; Erro: PWideChar): PWideChar; stdcall; external 'RaionCrypto64.dll';
function CriptografaModoCompativel(Texto: PWideChar; Chave: PWideChar; Erro: PWideChar): PWideChar; stdcall; external 'RaionCrypto64.dll';
function DesCriptografaModoCompativel(Texto: PWideChar; Chave: PWideChar; Erro: PWideChar): PWideChar; stdcall; external 'RaionCrypto64.dll';
function CriptografiaAssimetrica(Texto: PWideChar; Chave: PWideChar; Erro: PWideChar; SaidaTamanhoFixo: Word): PWideChar; stdcall; external 'RaionCrypto64.dll';
procedure RaionCrypto_LiberarMemoria(Ponteiro: Pointer); stdcall; external 'RaionCrypto64.dll';
function StringParaArrayInteiro(Texto: PWideChar; Saida: PWord): Boolean; stdcall; external 'RaionCrypto64.dll';
function ArrayInteiroParaString(Entrada: PWord; TamanhoEntrada: Integer): PWideChar; stdcall; external 'RaionCrypto64.dll';
```

```delphi
const
  chave = 'chave para criptografia';
...

var
  texto, textoSaida, sErro : String;
  textoSaidaWide : PWideChar;
  ErroBuffer : TErroBuffer;
...

FillChar(ErroBuffer, SizeOf(ErroBuffer), 0);

textoSaidaWide := CriptografaUTF16(
  PWideChar(texto),
  PWideChar(chave),
  @ErroBuffer[0]
);

if textoSaidaWide = nil then
Begin
  sErro := PWideChar(@ErroBuffer[0]);
  // Use a mensagem de retorno de erro
  Abort;
End;

try
  textoSaida := String(textoSaidaWide);
finally
  RaionCrypto_LiberarMemoria(textoSaidaWide);
end;
```

---

```delphi
var
  texto, textoSaida, sErro : String;
  textoSaidaWide : PWideChar;
  ErroBuffer : TErroBuffer;
...

FillChar(ErroBuffer, SizeOf(ErroBuffer), 0);

textoSaidaWide := DesCriptografaUTF16(
  PWideChar(texto),
  PWideChar(chave),
  @ErroBuffer[0]);

if textoSaidaWide = nil then
Begin
  sErro := PWideChar(@ErroBuffer[0]);
  // Use a mensagem de retorno de erro
  Abort;
End;

try
  textoSaida := String(textoSaidaWide);
finally
  RaionCrypto_LiberarMemoria(textoSaidaWide);
end;
```

---

## 4. Integração da Biblioteca com C#

Para demonstrar a utilização da biblioteca em outra tecnologia, foi desenvolvida uma aplicação cliente denominada **ToolRaionCrypto**, utilizando **C# e Windows Forms**.

A aplicação é disponibilizada com o código-fonte e também em versão compilada, dependendo apenas da DLL correspondente.

A aplicação consome diretamente as funções exportadas pela RaionCrypto, permitindo executar as operações de criptografia e descriptografia sem incorporar internamente a implementação do mecanismo.

A integração utiliza chamadas nativas por meio de P/Invoke (`DllImport`), demonstrando a comunicação entre uma aplicação gerenciada e uma biblioteca externa.

A ferramenta disponibiliza:

- Seleção do modo de criptografia.
- Entrada do texto e da chave.
- Criptografia e descriptografia.
- Visualização dos resultados.
- Salvamento do conteúdo criptografado em arquivo.
- Abertura de arquivos previamente gerados.

---

### 4.1 Exemplos de Uso

#### Criptografando

![Passos para criptografar](imagens/01.jpg)

#### Copiando o resultado criptografado e testando a descriptografia.

<p align="center">
  <img src="imagens/02.jpg" width="48%">
  <img src="imagens/03.jpg" width="48%">
</p>

#### Salvando e abrindo arquivo criptografado.

![Salvando criptografia em arquivo](imagens/04.jpg)

## 5. Gerenciamento de Memória e Interoperabilidade

Um dos desafios técnicos do projeto foi estabelecer uma comunicação segura e consistente entre a aplicação C# e a biblioteca nativa.

Como os resultados são alocados pela DLL, a aplicação cliente precisa respeitar o contrato de memória definido pela biblioteca.

Para isso, foi disponibilizada uma função específica para liberação dos ponteiros retornados, garantindo que a memória seja liberada pelo mesmo módulo responsável por sua alocação.

Na aplicação C#, os resultados são recebidos como `IntPtr`, convertidos para strings gerenciadas e posteriormente liberados por meio da função exportada pela DLL.

Também foram considerados:

- Utilização de `PWideChar` na interface nativa.
- Conversão de strings Unicode.
- Tratamento de buffers para mensagens de erro.
- Compatibilidade entre convenções de chamada.
- Compatibilidade entre arquiteturas de 32 e 64 bits.

Esses cuidados permitem que a comunicação entre as tecnologias ocorra de maneira previsível, respeitando os limites de responsabilidade de cada aplicação.

---

## 6. Compatibilidade de Dados e Arquivos

A preservação dos dados durante o armazenamento e a recuperação foi um requisito importante desde a concepção do projeto.

O conteúdo criptografado é armazenado em formato binário, utilizando dois bytes por unidade de código UTF-16, conforme o formato definido pela biblioteca.

A aplicação realiza a conversão entre o texto e sua representação numérica antes da gravação, repetindo o processo inverso durante a abertura do arquivo.

Essa abordagem permite preservar o conteúdo sem depender de conversões textuais que possam modificar os caracteres durante o armazenamento.

Outro cuidado foi manter a compatibilidade do formato utilizado, permitindo que arquivos gerados por uma aplicação possam ser utilizados pela outra, desde que respeitadas as condições do respectivo modo de criptografia.

---

## 7. Tecnologias e Decisões de Implementação

O projeto reúne conceitos e recursos utilizados no desenvolvimento de aplicações desktop e bibliotecas reutilizáveis.

**Tecnologias e recursos envolvidos:**

- C#.
- Windows Forms.
- Bibliotecas DLL nativas.
- P/Invoke e `DllImport`.
- Manipulação de ponteiros e memória.
- Unicode e UTF-16.
- Operações com arquivos binários.
- Compatibilidade entre arquiteturas x86 e x64.

A decisão de separar o mecanismo criptográfico da aplicação cliente teve como objetivo favorecer a reutilização e permitir sua integração com diferentes sistemas.

A utilização de uma interface nativa baseada em ponteiros também exigiu atenção especial ao contrato de memória, à conversão de caracteres e à compatibilidade entre as tecnologias.

O mecanismo possui implementação própria, cuja lógica interna não faz parte da documentação pública deste projeto. Sua apresentação concentra-se na utilização da biblioteca, em sua integração e nas características técnicas da solução.

**Observação:** o RaionCrypto apresenta um mecanismo criptográfico próprio, com finalidade de estudo, desenvolvimento e demonstração técnica. Não se propõe a substituir algoritmos padronizados e amplamente analisados, como AES, em aplicações que exigem garantias de segurança criptográfica estabelecidas.

---

## 8. Execução da Aplicação

Para utilizar a ferramenta, é necessário disponibilizar a biblioteca correspondente à arquitetura da aplicação.

**Pré-requisitos**

- Windows.
- Biblioteca `RaionCrypto32.dll` ou `RaionCrypto64.dll`, conforme a arquitetura utilizada.
- Aplicação cliente compilada para a arquitetura correspondente.

**Inicialização**

Com a biblioteca disponível no local de execução da aplicação, basta iniciar a ferramenta Windows Forms.

A aplicação permite selecionar o modo desejado, informar o texto e a chave e executar as operações disponibilizadas.

---

## 9. Benefícios e Diferenciais

- **Mecanismo criptográfico reutilizável**, disponibilizado por meio de DLL.
- **Diferentes modos de operação**, considerando necessidades distintas de representação dos dados.
- **Representação de um byte por caractere** no Modo Compatível.
- **Integração entre tecnologias**, demonstrada pelo consumo da biblioteca em C#.
- **Interoperabilidade nativa**, utilizando P/Invoke e funções exportadas.
- **Gerenciamento explícito de memória**, respeitando o contrato entre a DLL e a aplicação cliente.
- **Compatibilidade de arquivos** entre aplicações que utilizam o mesmo formato.
- **Versões para 32 e 64 bits**.

O RaionCrypto demonstra a aplicação de conhecimentos em desenvolvimento de software, criação de bibliotecas, integração entre tecnologias e atenção aos detalhes envolvidos na comunicação entre diferentes ambientes de execução.