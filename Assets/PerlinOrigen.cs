using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerlinOrigen : MonoBehaviour
{
     Dictionary<int, GameObject> _tileset;
     Dictionary<int, GameObject> _tileGroups;

    [SerializeField]private GameObject _prefabsPlains;
    [SerializeField]private GameObject _prefabsForest;
    [SerializeField] private GameObject _prefabsHills;
    [SerializeField] private GameObject _prefabsMountains;

    private int _mapWidth = 160;
    private int _mapHeight = 90;

    private List<List<int>> _noiseGrid= new List<List<int>>();
    private List<List<GameObject>> _tileGrid= new List<List<GameObject>>();

    private float magnification = 7f;

    private int _xOffset = 0;
    private int _yOffset = 0;

     void Start()
    {
        CreateTileset();
        CreateTileGroups();
        GenerateMap();

    }

     void CreateTileGroups()
    {
        //creamos objetos vacios para agrupar las losetas del mismo tipo

        _tileGroups = new Dictionary<int, GameObject>();

        foreach (KeyValuePair<int, GameObject> prefabPair in _tileset) //creamos un grupo para cada prefab
        {
            GameObject tile_group = new GameObject(prefabPair.Value.name);
            tile_group.transform.parent = gameObject.transform;
            tile_group.transform.localPosition = new Vector3(0, 0, 0);
            _tileGroups.Add(prefabPair.Key, tile_group);
        }
    }

  
     void CreateTileset()
    {
        //Añadimos las losetas al diccionario y le asignamos un valor
        _tileset = new Dictionary<int, GameObject>();
        _tileset.Add(0, _prefabsPlains);
        _tileset.Add(1, _prefabsForest);
        _tileset.Add(2, _prefabsHills);
        _tileset.Add(3, _prefabsMountains);

    }

     void GenerateMap()
    {
        //generamos un grid usando uperling 2d. Se almacena en una lista perling y otra lisa para los tile gameObjects
        for (int x = 0; x < _mapWidth; x++) {

            _noiseGrid.Add(new List<int>());
            _tileGrid.Add(new List<GameObject>());

            for (int y = 0; y < _mapHeight; y++)
            {
                int tile_id = GetIdUsingPerlin(x, y);
                _noiseGrid[x].Add(tile_id);
                CreateTile(tile_id, x, y);
            }
        }
    }

     int GetIdUsingPerlin(int x, int y)
    {
        //con las coordenadas de entrada generamos un valor Perling para ser convertido en un id
        float raw_perlin = Mathf.PerlinNoise((x - _xOffset) /magnification, (y - _yOffset)/ magnification);

        float clamp_perling = Mathf.Clamp01(raw_perlin); //para que no se salga de 1 y no sea menos de 0
        float scaled_perlin= clamp_perling*_tileset.Count; //creamos la escala para cada uno de los prefabs

        //comprobamos si sale un c4, si es aasi lo cambiamos a 3 para que sea de 0-3

        if (scaled_perlin == _tileset.Count)//cuando el scaled_perling es 4
        {
            scaled_perlin=(_tileset.Count-1 ); //scaled_perling = 3;
        }

        return Mathf.FloorToInt(scaled_perlin); //devolvemos 0, 1 ,2 o 3 segun el prefab

    }

    void  CreateTile(int  tile_id, int x, int y)
    {
        GameObject tilePrefab= _tileset[tile_id]; //cogemos el prefab
        GameObject tileGroup = _tileGroups[tile_id];
        GameObject tile = Instantiate(tilePrefab, tileGroup.transform);

        tile.name= string.Format("tile_x{0}_y{1}", x, y);
        tile.transform.localPosition= new Vector3(x, y, 0);

        _tileGrid[x].Add(tile); ///lo añadimos al tilegrig
    }

}
