using UnityEngine;

public class Glyph : MonoBehaviour
{
    public GameObject glyphDoor;
    public bool isCorrectGlyph = false;
    public Material target;
    public Material success;
    public Material penalty;
    public Renderer glyph;

    private GlyphDoor glyphDoorScript;

    void Awake()
    {
        // Cache the glyphDoorScript reference for efficiency
        glyphDoorScript = glyphDoor.GetComponent<GlyphDoor>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Remove position comparison to register hits from any direction
        if (isCorrectGlyph)
        {
            glyphDoorScript.Unlock();
            GetComponent<Collider>().enabled = false;
            glyph.material = success;
            isCorrectGlyph = false;
        }
        else
        {
            glyphDoorScript.ResetGlyphs();
        }
    }

    public void ResetGlyph(bool active)
    {
        glyph.material = active ? target : penalty;
        GetComponent<Collider>().enabled = true;
        isCorrectGlyph = active;
    }
}

