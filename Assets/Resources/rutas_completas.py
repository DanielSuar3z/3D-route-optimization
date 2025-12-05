import osmnx as ox
import matplotlib.pyplot as plt
import networkx as nx
import folium
import random
import csv

# ---------------------------
# 1. Descargar el grafo real
# ---------------------------
#Ruta 1
orig_point = (34.1019, -118.3386)  # Hollywood Blvd & Highland Ave
dest_point = (34.097976, -118.331051)

#Rura 2
#orig_point = (1.620054, -75.611428) 
#dest_point = (1.615166, -75.613900)

G = ox.graph_from_point(orig_point, dist=750, network_type="walk")

# -----------------------------
# 2. Obtener nodos más cercanos
# -----------------------------
nodo_inicio = ox.distance.nearest_nodes(G, X=orig_point[1], Y=orig_point[0])
nodo_fin = ox.distance.nearest_nodes(G, X=dest_point[1], Y=dest_point[0])

# -------------------------------------
# 3. Parámetros del Algoritmo Genético
# -------------------------------------
TAM_POBLACION = 50
GENERACIONES = 40
PROB_MUTACION = 0.2
SIN_MEJORA_LIMITE = 10

# -------------------------
# 4. Generar una ruta válida
# -------------------------
def generar_ruta():
    try:
        ruta_directa = nx.shortest_path(G, nodo_inicio, nodo_fin, weight='length')
        intermedios = random.sample(ruta_directa[1:-1], min(5, len(ruta_directa) - 2)) if len(ruta_directa) > 6 else []
        ruta = [nodo_inicio] + intermedios + [nodo_fin]
        return ruta
    except:
        return [nodo_inicio, nodo_fin]

# -----------------------
# 5. Evaluar una solución
# -----------------------
def calcular_distancia(ruta):
    distancia_total = 0
    for i in range(len(ruta) - 1):
        try:
            subruta = nx.shortest_path_length(G, ruta[i], ruta[i + 1], weight='length')
            distancia_total += subruta
        except nx.NetworkXNoPath:
            return float('inf')  # Penaliza rutas sin conexión
    return distancia_total

# --------------
# 6. Mutación
# --------------
def mutar(ruta):
    if random.random() < PROB_MUTACION and len(ruta) > 3:
        idx1, idx2 = random.sample(range(1, len(ruta) - 1), 2)
        ruta[idx1], ruta[idx2] = ruta[idx2], ruta[idx1]
    return ruta

# -------------
# 7. Cruce
# -------------
def cruzar(ruta1, ruta2):
    punto = random.randint(1, len(ruta1) - 2)
    hijo = ruta1[:punto] + [n for n in ruta2 if n not in ruta1[:punto]]
    hijo = hijo[:len(ruta1)]
    if hijo[0] != nodo_inicio:
        hijo.insert(0, nodo_inicio)
    if hijo[-1] != nodo_fin:
        hijo.append(nodo_fin)
    return hijo

# ------------------------------
# 8. Algoritmo Genético Principal
# ------------------------------
def algoritmo_genetico():
    poblacion = [generar_ruta() for _ in range(TAM_POBLACION)]
    mejor_distancia = float('inf')
    sin_mejora = 0
    historial = []

    for gen in range(GENERACIONES):
        poblacion = sorted(poblacion, key=calcular_distancia)
        mejor_actual = calcular_distancia(poblacion[0])
        historial.append(mejor_actual)
        print(f"Gen {gen + 1}: Mejor distancia = {mejor_actual:.2f}")

        if mejor_actual < mejor_distancia:
            mejor_distancia = mejor_actual
            sin_mejora = 0
        else:
            sin_mejora += 1

        if sin_mejora >= SIN_MEJORA_LIMITE:
            break

        nueva_poblacion = poblacion[:10]  # elitismo
        while len(nueva_poblacion) < TAM_POBLACION:
            padre1, padre2 = random.sample(poblacion[:25], 2)
            hijo = cruzar(padre1, padre2)
            hijo = mutar(hijo)
            nueva_poblacion.append(hijo)

        poblacion = nueva_poblacion
        
    plt.plot(historial, marker="o")
    plt.title("Evolucion de la mejor distancia")
    plt.xlabel("Generación")
    plt.ylabel("Distancia")
    plt.grid(True)
    plt.savefig("Evolucion_mejor_distancia.png")
    plt.show()

    return poblacion[0]

# -----------------------
# 9. Mostrar con Folium
# -----------------------
def mostrar_ruta(ruta):
    coords = []
    for i in range(len(ruta) - 1):
        try:
            subruta = nx.shortest_path(G, ruta[i], ruta[i+1], weight='length')
            coords += [(G.nodes[n]['y'], G.nodes[n]['x']) for n in subruta[:-1]]
        except nx.NetworkXNoPath:
            continue
    coords.append((G.nodes[ruta[-1]]['y'], G.nodes[ruta[-1]]['x']))

    mapa = folium.Map(location=coords[0], zoom_start=17)
    folium.PolyLine(coords, color='blue', weight=5).add_to(mapa)
    for i, punto in enumerate(coords):
        folium.Marker(punto, popup=f"Punto {i}").add_to(mapa)
    mapa.save("mejor_ruta.html")

def guardar_ruta_csv(ruta, nombre_archivo="ruta_optima.csv"):
    with open(nombre_archivo, 'w', newline='') as csvfile:
        writer = csv.writer(csvfile)
        writer.writerow(["latitud", "longitud"])

        nodos_visitados = []

        for i in range(len(ruta) - 1):
            try:
                subruta = nx.shortest_path(G, ruta[i], ruta[i+1], weight='length')
                nodos_visitados.extend(subruta[:-1])  # excluye duplicado final
            except nx.NetworkXNoPath:
                continue

        nodos_visitados.append(ruta[-1])  # agrega último nodo

        for n in nodos_visitados:
            lat = G.nodes[n]['y']
            lon = G.nodes[n]['x']
            writer.writerow([lat, lon])

# -----------------------
# 10. Ejecutar todo
# -----------------------
if __name__ == "__main__":
    mejor = algoritmo_genetico()
    mostrar_ruta(mejor)
    guardar_ruta_csv(mejor)
    print("Ruta generada y guardada como 'mejor_ruta.html'")

