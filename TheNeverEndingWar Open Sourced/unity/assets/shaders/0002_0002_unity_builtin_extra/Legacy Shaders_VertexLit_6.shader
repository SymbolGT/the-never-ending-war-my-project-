//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Legacy Shaders/VertexLit" {
Properties {

_Color ("Main Color", Color) = (1,1,1,1)

_SpecColor ("Spec Color", Color) = (1,1,1,1)

_Emission ("Emissive Color", Color) = (0,0,0,0)

[PowerSlider(5.0)] _Shininess ("Shininess", Range(0.01, 1)) = 0.699999988079071

_MainTex ("Base (RGB)", 2D) = "white" { }

}
SubShader {
 LOD 100
 Tags { "RenderType" = "Opaque" }
 Pass {
  LOD 100
  Tags { "LIGHTMODE" = "Vertex" "RenderType" = "Opaque" }
  GpuProgramID 176849
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
bool u_xlatb2;
vec3 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
float u_xlat36;
int u_xlati37;
mediump float u_xlat16_43;
mediump float u_xlat16_44;
void main()
{
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat0.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat1.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat2.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat3.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].www + u_xlat4.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].www + u_xlat5.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].yyy;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].xxx + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].zzz + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].www + u_xlat6.xyz;
    u_xlat1.xyz = u_xlat1.xyz * in_POSITION0.yyy;
    u_xlat0.xyz = u_xlat0.xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat2.xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat3.xyz + u_xlat0.xyz;
    u_xlat1.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat1.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat1.z = dot(u_xlat6.xyz, in_NORMAL0.xyz);
    u_xlat36 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat1.xyz = vec3(u_xlat36) * u_xlat1.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_43 = _Shininess * 128.0;
    u_xlat16_8.xyz = u_xlat16_7.xyz;
    u_xlat16_9.x = float(0.0);
    u_xlat16_9.y = float(0.0);
    u_xlat16_9.z = float(0.0);
    for(int u_xlati_loop_1 = 0 ; u_xlati_loop_1<unity_VertexLightParams.x ; u_xlati_loop_1++)
    {
        u_xlat16_44 = dot(u_xlat1.xyz, unity_LightPosition[u_xlati_loop_1].xyz);
        u_xlat16_44 = max(u_xlat16_44, 0.0);
        u_xlat16_10.xyz = vec3(u_xlat16_44) * _Color.xyz;
        u_xlat16_10.xyz = u_xlat16_10.xyz * unity_LightColor[u_xlati_loop_1].xyz;
        u_xlatb2 = 0.0<u_xlat16_44;
        if(u_xlatb2){
            u_xlat16_11.xyz = (-u_xlat0.xyz) * vec3(u_xlat36) + unity_LightPosition[u_xlati_loop_1].xyz;
            u_xlat16_44 = dot(u_xlat16_11.xyz, u_xlat16_11.xyz);
            u_xlat16_44 = inversesqrt(u_xlat16_44);
            u_xlat16_11.xyz = vec3(u_xlat16_44) * u_xlat16_11.xyz;
            u_xlat16_44 = dot(u_xlat1.xyz, u_xlat16_11.xyz);
            u_xlat16_44 = max(u_xlat16_44, 0.0);
            u_xlat16_44 = log2(u_xlat16_44);
            u_xlat16_44 = u_xlat16_43 * u_xlat16_44;
            u_xlat16_44 = exp2(u_xlat16_44);
            u_xlat16_44 = min(u_xlat16_44, 1.0);
            u_xlat16_44 = u_xlat16_44 * 0.5;
            u_xlat16_9.xyz = vec3(u_xlat16_44) * unity_LightColor[u_xlati_loop_1].xyz + u_xlat16_9.xyz;
        }
        u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.5, 0.5, 0.5);
        u_xlat16_10.xyz = min(u_xlat16_10.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_8.xyz = u_xlat16_8.xyz + u_xlat16_10.xyz;
    }
    vs_COLOR1.xyz = u_xlat16_9.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_COLOR0.xyz = u_xlat16_8.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    SV_Target0.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 4832 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
int u_xlati2;
vec3 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec3 u_xlat12;
bool u_xlatb14;
float u_xlat37;
mediump float u_xlat16_43;
mediump float u_xlat16_44;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat12.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat12.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat12.xyz;
    u_xlat12.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat12.xyz;
    u_xlat12.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat12.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat1.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat2.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat3.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].www + u_xlat4.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].www + u_xlat5.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].yyy;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].xxx + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].zzz + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].www + u_xlat6.xyz;
    u_xlat1.xyz = u_xlat1.xyz * in_POSITION0.yyy;
    u_xlat12.xyz = u_xlat12.xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat12.xyz = u_xlat2.xyz * in_POSITION0.zzz + u_xlat12.xyz;
    u_xlat12.xyz = u_xlat3.xyz + u_xlat12.xyz;
    u_xlat1.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat1.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat1.z = dot(u_xlat6.xyz, in_NORMAL0.xyz);
    u_xlat37 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat37 = inversesqrt(u_xlat37);
    u_xlat1.xyz = vec3(u_xlat37) * u_xlat1.xyz;
    u_xlat37 = dot(u_xlat12.xyz, u_xlat12.xyz);
    u_xlat37 = inversesqrt(u_xlat37);
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_43 = _Shininess * 128.0;
    u_xlat16_8.xyz = u_xlat16_7.xyz;
    u_xlat16_9.x = float(0.0);
    u_xlat16_9.y = float(0.0);
    u_xlat16_9.z = float(0.0);
    for(int u_xlati_loop_1 = 0 ; u_xlati_loop_1<unity_VertexLightParams.x ; u_xlati_loop_1++)
    {
        u_xlat16_44 = dot(u_xlat1.xyz, unity_LightPosition[u_xlati_loop_1].xyz);
        u_xlat16_44 = max(u_xlat16_44, 0.0);
        u_xlat16_10.xyz = vec3(u_xlat16_44) * _Color.xyz;
        u_xlat16_10.xyz = u_xlat16_10.xyz * unity_LightColor[u_xlati_loop_1].xyz;
        u_xlatb14 = 0.0<u_xlat16_44;
        if(u_xlatb14){
            u_xlat16_11.xyz = (-u_xlat12.xyz) * vec3(u_xlat37) + unity_LightPosition[u_xlati_loop_1].xyz;
            u_xlat16_44 = dot(u_xlat16_11.xyz, u_xlat16_11.xyz);
            u_xlat16_44 = inversesqrt(u_xlat16_44);
            u_xlat16_11.xyz = vec3(u_xlat16_44) * u_xlat16_11.xyz;
            u_xlat16_44 = dot(u_xlat1.xyz, u_xlat16_11.xyz);
            u_xlat16_44 = max(u_xlat16_44, 0.0);
            u_xlat16_44 = log2(u_xlat16_44);
            u_xlat16_44 = u_xlat16_43 * u_xlat16_44;
            u_xlat16_44 = exp2(u_xlat16_44);
            u_xlat16_44 = min(u_xlat16_44, 1.0);
            u_xlat16_44 = u_xlat16_44 * 0.5;
            u_xlat16_9.xyz = vec3(u_xlat16_44) * unity_LightColor[u_xlati_loop_1].xyz + u_xlat16_9.xyz;
        }
        u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.5, 0.5, 0.5);
        u_xlat16_10.xyz = min(u_xlat16_10.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_8.xyz = u_xlat16_8.xyz + u_xlat16_10.xyz;
    }
    vs_COLOR1.xyz = u_xlat16_9.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_COLOR0.xyz = u_xlat16_8.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat1.wwww + u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    SV_Target0.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 5266 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "POINT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	mediump vec4 unity_LightAtten[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec3 u_xlat2;
bool u_xlatb2;
mediump vec4 u_xlat16_3;
vec3 u_xlat4;
vec3 u_xlat5;
bool u_xlatb5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
vec3 u_xlat9;
bool u_xlatb9;
float u_xlat10;
vec3 u_xlat11;
vec3 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump vec3 u_xlat16_14;
vec3 u_xlat15;
vec3 u_xlat16;
bool u_xlatb16;
float u_xlat17;
mediump vec3 u_xlat16_18;
vec3 u_xlat19;
vec3 u_xlat21;
mediump vec3 u_xlat16_22;
int u_xlati24;
bool u_xlatb24;
mediump vec3 u_xlat16_25;
mediump vec3 u_xlat16_26;
vec3 u_xlat28;
vec3 u_xlat29;
bool u_xlatb29;
vec3 u_xlat31;
vec3 u_xlat32;
bool u_xlatb32;
vec3 u_xlat35;
vec3 u_xlat36;
bool u_xlatb36;
mediump float u_xlat16_41;
bool u_xlatb43;
mediump float u_xlat16_44;
mediump float u_xlat16_45;
float u_xlat48;
bool u_xlatb48;
float u_xlat51;
bool u_xlatb51;
float u_xlat55;
bool u_xlatb55;
float u_xlat58;
float u_xlat61;
float u_xlat62;
mediump float u_xlat16_63;
mediump float u_xlat16_64;
bool u_xlatb65;
float u_xlat67;
bool u_xlatb68;
float u_xlat70;
bool u_xlatb72;
void main()
{
    u_xlatb0 = unity_LightPosition[1].w!=0.0;
    u_xlat19.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat19.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat19.xyz;
    u_xlat19.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat19.xyz;
    u_xlat19.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat19.xyz;
    u_xlat19.xyz = u_xlat19.xyz * in_POSITION0.yyy;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat1.xyz;
    u_xlat19.xyz = u_xlat1.xyz * in_POSITION0.xxx + u_xlat19.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat1.xyz;
    u_xlat19.xyz = u_xlat1.xyz * in_POSITION0.zzz + u_xlat19.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat1.xyz;
    u_xlat19.xyz = u_xlat19.xyz + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat19.xyz) * unity_LightPosition[1].www + unity_LightPosition[1].xyz;
    u_xlat58 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlatb2 = unity_LightAtten[1].w<u_xlat58;
    u_xlatb0 = u_xlatb0 && u_xlatb2;
    u_xlat2.x = unity_LightAtten[1].z * u_xlat58 + 1.0;
    u_xlat58 = max(u_xlat58, 9.99999997e-07);
    u_xlat58 = inversesqrt(u_xlat58);
    u_xlat2.x = float(1.0) / u_xlat2.x;
    u_xlat2.x = u_xlat2.x * 0.5;
    u_xlat16_3.x = (u_xlatb0) ? 0.0 : u_xlat2.x;
    u_xlat2.xyz = vec3(u_xlat58) * u_xlat1.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].www + u_xlat4.xyz;
    u_xlat4.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].www + u_xlat5.xyz;
    u_xlat4.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].www + u_xlat5.xyz;
    u_xlat4.z = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat0.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat4.xyz = u_xlat0.xxx * u_xlat4.xyz;
    u_xlat16_22.x = dot(u_xlat4.xyz, u_xlat2.xyz);
    u_xlat16_22.x = max(u_xlat16_22.x, 0.0);
    u_xlat16_6.xyz = u_xlat16_22.xxx * _Color.xyz;
    u_xlatb0 = 0.0<u_xlat16_22.x;
    u_xlat16_22.xyz = u_xlat16_6.xyz * unity_LightColor[1].xyz;
    u_xlat16_22.xyz = u_xlat16_3.xxx * u_xlat16_22.xyz;
    u_xlat16_22.xyz = min(u_xlat16_22.xyz, vec3(1.0, 1.0, 1.0));
    u_xlatb2 = unity_LightPosition[0].w!=0.0;
    u_xlat21.xyz = (-u_xlat19.xyz) * unity_LightPosition[0].www + unity_LightPosition[0].xyz;
    u_xlat61 = dot(u_xlat21.xyz, u_xlat21.xyz);
    u_xlatb5 = unity_LightAtten[0].w<u_xlat61;
    u_xlatb2 = u_xlatb2 && u_xlatb5;
    u_xlat5.x = unity_LightAtten[0].z * u_xlat61 + 1.0;
    u_xlat61 = max(u_xlat61, 9.99999997e-07);
    u_xlat61 = inversesqrt(u_xlat61);
    u_xlat5.x = float(1.0) / u_xlat5.x;
    u_xlat5.x = u_xlat5.x * 0.5;
    u_xlat16_6.x = (u_xlatb2) ? 0.0 : u_xlat5.x;
    u_xlat5.xyz = u_xlat21.xyz * vec3(u_xlat61);
    u_xlat16_25.x = dot(u_xlat4.xyz, u_xlat5.xyz);
    u_xlat16_25.x = max(u_xlat16_25.x, 0.0);
    u_xlat16_7.xyz = u_xlat16_25.xxx * _Color.xyz;
    u_xlatb2 = 0.0<u_xlat16_25.x;
    u_xlat16_25.xyz = u_xlat16_7.xyz * unity_LightColor[0].xyz;
    u_xlat16_25.xyz = u_xlat16_6.xxx * u_xlat16_25.xyz;
    u_xlat16_25.xyz = min(u_xlat16_25.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_25.xyz = u_xlat16_25.xyz + u_xlat16_7.xyz;
    u_xlatb5 = 0<unity_VertexLightParams.x;
    u_xlat16_25.xyz = (bool(u_xlatb5)) ? u_xlat16_25.xyz : u_xlat16_7.xyz;
    u_xlat16_22.xyz = u_xlat16_22.xyz + u_xlat16_25.xyz;
    u_xlati24 = u_xlatb5 ? 1 : int(0);
    u_xlatb43 = u_xlati24<unity_VertexLightParams.x;
    u_xlati24 = (u_xlatb43) ? 2 : u_xlati24;
    u_xlat16_22.xyz = (bool(u_xlatb43)) ? u_xlat16_22.xyz : u_xlat16_25.xyz;
    u_xlat8.xyz = (-u_xlat19.xyz) * unity_LightPosition[2].www + unity_LightPosition[2].xyz;
    u_xlat62 = dot(u_xlat8.xyz, u_xlat8.xyz);
    u_xlatb65 = unity_LightAtten[2].w<u_xlat62;
    u_xlatb9 = unity_LightPosition[2].w!=0.0;
    u_xlatb65 = u_xlatb65 && u_xlatb9;
    u_xlat9.x = unity_LightAtten[2].z * u_xlat62 + 1.0;
    u_xlat62 = max(u_xlat62, 9.99999997e-07);
    u_xlat62 = inversesqrt(u_xlat62);
    u_xlat9.x = float(1.0) / u_xlat9.x;
    u_xlat9.x = u_xlat9.x * 0.5;
    u_xlat16_25.x = (u_xlatb65) ? 0.0 : u_xlat9.x;
    u_xlat9.xyz = vec3(u_xlat62) * u_xlat8.xyz;
    u_xlat16_44 = dot(u_xlat4.xyz, u_xlat9.xyz);
    u_xlat16_44 = max(u_xlat16_44, 0.0);
    u_xlat16_7.xyz = vec3(u_xlat16_44) * _Color.xyz;
    u_xlatb65 = 0.0<u_xlat16_44;
    u_xlat16_7.xyz = u_xlat16_7.xyz * unity_LightColor[2].xyz;
    u_xlat16_7.xyz = u_xlat16_25.xxx * u_xlat16_7.xyz;
    u_xlat16_7.xyz = min(u_xlat16_7.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_7.xyz = u_xlat16_22.xyz + u_xlat16_7.xyz;
    u_xlatb9 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb9 = u_xlatb43 && u_xlatb9;
    u_xlat16_22.xyz = (bool(u_xlatb9)) ? u_xlat16_7.xyz : u_xlat16_22.xyz;
    u_xlat28.xyz = (-u_xlat19.xyz) * unity_LightPosition[3].www + unity_LightPosition[3].xyz;
    u_xlat10 = dot(u_xlat28.xyz, u_xlat28.xyz);
    u_xlatb29 = unity_LightAtten[3].w<u_xlat10;
    u_xlatb48 = unity_LightPosition[3].w!=0.0;
    u_xlatb29 = u_xlatb29 && u_xlatb48;
    u_xlat48 = unity_LightAtten[3].z * u_xlat10 + 1.0;
    u_xlat10 = max(u_xlat10, 9.99999997e-07);
    u_xlat10 = inversesqrt(u_xlat10);
    u_xlat48 = float(1.0) / u_xlat48;
    u_xlat48 = u_xlat48 * 0.5;
    u_xlat16_44 = (u_xlatb29) ? 0.0 : u_xlat48;
    u_xlat29.xyz = u_xlat28.xyz * vec3(u_xlat10);
    u_xlat16_63 = dot(u_xlat4.xyz, u_xlat29.xyz);
    u_xlat16_63 = max(u_xlat16_63, 0.0);
    u_xlat16_7.xyz = vec3(u_xlat16_63) * _Color.xyz;
    u_xlatb29 = 0.0<u_xlat16_63;
    u_xlat16_7.xyz = u_xlat16_7.xyz * unity_LightColor[3].xyz;
    u_xlat16_7.xyz = vec3(u_xlat16_44) * u_xlat16_7.xyz;
    u_xlat16_7.xyz = min(u_xlat16_7.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_7.xyz = u_xlat16_22.xyz + u_xlat16_7.xyz;
    u_xlati24 = (u_xlatb9) ? 3 : u_xlati24;
    u_xlatb48 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb48 = u_xlatb9 && u_xlatb48;
    u_xlat16_22.xyz = (bool(u_xlatb48)) ? u_xlat16_7.xyz : u_xlat16_22.xyz;
    u_xlat11.xyz = (-u_xlat19.xyz) * unity_LightPosition[4].www + unity_LightPosition[4].xyz;
    u_xlat67 = dot(u_xlat11.xyz, u_xlat11.xyz);
    u_xlatb68 = unity_LightAtten[4].w<u_xlat67;
    u_xlatb12 = unity_LightPosition[4].w!=0.0;
    u_xlatb68 = u_xlatb68 && u_xlatb12;
    u_xlat12.x = unity_LightAtten[4].z * u_xlat67 + 1.0;
    u_xlat67 = max(u_xlat67, 9.99999997e-07);
    u_xlat67 = inversesqrt(u_xlat67);
    u_xlat12.x = float(1.0) / u_xlat12.x;
    u_xlat12.x = u_xlat12.x * 0.5;
    u_xlat16_63 = (u_xlatb68) ? 0.0 : u_xlat12.x;
    u_xlat12.xyz = vec3(u_xlat67) * u_xlat11.xyz;
    u_xlat16_7.x = dot(u_xlat4.xyz, u_xlat12.xyz);
    u_xlat16_7.x = max(u_xlat16_7.x, 0.0);
    u_xlat16_26.xyz = u_xlat16_7.xxx * _Color.xyz;
    u_xlatb68 = 0.0<u_xlat16_7.x;
    u_xlat16_7.xyz = u_xlat16_26.xyz * unity_LightColor[4].xyz;
    u_xlat16_7.xyz = vec3(u_xlat16_63) * u_xlat16_7.xyz;
    u_xlat16_7.xyz = min(u_xlat16_7.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_7.xyz = u_xlat16_22.xyz + u_xlat16_7.xyz;
    u_xlati24 = (u_xlatb48) ? 4 : u_xlati24;
    u_xlatb12 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb12 = u_xlatb48 && u_xlatb12;
    u_xlat16_22.xyz = (bool(u_xlatb12)) ? u_xlat16_7.xyz : u_xlat16_22.xyz;
    u_xlat31.xyz = (-u_xlat19.xyz) * unity_LightPosition[5].www + unity_LightPosition[5].xyz;
    u_xlat13 = dot(u_xlat31.xyz, u_xlat31.xyz);
    u_xlatb32 = unity_LightAtten[5].w<u_xlat13;
    u_xlatb51 = unity_LightPosition[5].w!=0.0;
    u_xlatb32 = u_xlatb32 && u_xlatb51;
    u_xlat51 = unity_LightAtten[5].z * u_xlat13 + 1.0;
    u_xlat13 = max(u_xlat13, 9.99999997e-07);
    u_xlat13 = inversesqrt(u_xlat13);
    u_xlat51 = float(1.0) / u_xlat51;
    u_xlat51 = u_xlat51 * 0.5;
    u_xlat16_7.x = (u_xlatb32) ? 0.0 : u_xlat51;
    u_xlat32.xyz = u_xlat31.xyz * vec3(u_xlat13);
    u_xlat16_26.x = dot(u_xlat4.xyz, u_xlat32.xyz);
    u_xlat16_26.x = max(u_xlat16_26.x, 0.0);
    u_xlat16_14.xyz = u_xlat16_26.xxx * _Color.xyz;
    u_xlatb32 = 0.0<u_xlat16_26.x;
    u_xlat16_26.xyz = u_xlat16_14.xyz * unity_LightColor[5].xyz;
    u_xlat16_26.xyz = u_xlat16_7.xxx * u_xlat16_26.xyz;
    u_xlat16_26.xyz = min(u_xlat16_26.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_26.xyz = u_xlat16_22.xyz + u_xlat16_26.xyz;
    u_xlati24 = (u_xlatb12) ? 5 : u_xlati24;
    u_xlatb51 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb51 = u_xlatb12 && u_xlatb51;
    u_xlat16_22.xyz = (bool(u_xlatb51)) ? u_xlat16_26.xyz : u_xlat16_22.xyz;
    u_xlat15.xyz = (-u_xlat19.xyz) * unity_LightPosition[6].www + unity_LightPosition[6].xyz;
    u_xlat70 = dot(u_xlat15.xyz, u_xlat15.xyz);
    u_xlatb72 = unity_LightAtten[6].w<u_xlat70;
    u_xlatb16 = unity_LightPosition[6].w!=0.0;
    u_xlatb72 = u_xlatb72 && u_xlatb16;
    u_xlat16.x = unity_LightAtten[6].z * u_xlat70 + 1.0;
    u_xlat70 = max(u_xlat70, 9.99999997e-07);
    u_xlat70 = inversesqrt(u_xlat70);
    u_xlat16.x = float(1.0) / u_xlat16.x;
    u_xlat16.x = u_xlat16.x * 0.5;
    u_xlat16_26.x = (u_xlatb72) ? 0.0 : u_xlat16.x;
    u_xlat16.xyz = vec3(u_xlat70) * u_xlat15.xyz;
    u_xlat16_45 = dot(u_xlat4.xyz, u_xlat16.xyz);
    u_xlat16_45 = max(u_xlat16_45, 0.0);
    u_xlat16_14.xyz = vec3(u_xlat16_45) * _Color.xyz;
    u_xlatb72 = 0.0<u_xlat16_45;
    u_xlat16_14.xyz = u_xlat16_14.xyz * unity_LightColor[6].xyz;
    u_xlat16_14.xyz = u_xlat16_26.xxx * u_xlat16_14.xyz;
    u_xlat16_14.xyz = min(u_xlat16_14.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_14.xyz = u_xlat16_22.xyz + u_xlat16_14.xyz;
    u_xlati24 = (u_xlatb51) ? 6 : u_xlati24;
    u_xlatb16 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb16 = u_xlatb51 && u_xlatb16;
    u_xlat16_22.xyz = (bool(u_xlatb16)) ? u_xlat16_14.xyz : u_xlat16_22.xyz;
    u_xlat35.xyz = (-u_xlat19.xyz) * unity_LightPosition[7].www + unity_LightPosition[7].xyz;
    u_xlat17 = dot(u_xlat35.xyz, u_xlat35.xyz);
    u_xlatb36 = unity_LightAtten[7].w<u_xlat17;
    u_xlatb55 = unity_LightPosition[7].w!=0.0;
    u_xlatb36 = u_xlatb36 && u_xlatb55;
    u_xlat55 = unity_LightAtten[7].z * u_xlat17 + 1.0;
    u_xlat17 = max(u_xlat17, 9.99999997e-07);
    u_xlat17 = inversesqrt(u_xlat17);
    u_xlat55 = float(1.0) / u_xlat55;
    u_xlat55 = u_xlat55 * 0.5;
    u_xlat16_45 = (u_xlatb36) ? 0.0 : u_xlat55;
    u_xlat36.xyz = u_xlat35.xyz * vec3(u_xlat17);
    u_xlat16_64 = dot(u_xlat4.xyz, u_xlat36.xyz);
    u_xlat16_64 = max(u_xlat16_64, 0.0);
    u_xlat16_14.xyz = vec3(u_xlat16_64) * _Color.xyz;
    u_xlatb36 = 0.0<u_xlat16_64;
    u_xlat16_14.xyz = u_xlat16_14.xyz * unity_LightColor[7].xyz;
    u_xlat16_14.xyz = vec3(u_xlat16_45) * u_xlat16_14.xyz;
    u_xlat16_14.xyz = min(u_xlat16_14.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_14.xyz = u_xlat16_22.xyz + u_xlat16_14.xyz;
    u_xlati24 = (u_xlatb16) ? 7 : u_xlati24;
    u_xlatb24 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb24 = u_xlatb24 && u_xlatb16;
    vs_COLOR0.xyz = (bool(u_xlatb24)) ? u_xlat16_14.xyz : u_xlat16_22.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    u_xlat55 = dot(u_xlat19.xyz, u_xlat19.xyz);
    u_xlat55 = inversesqrt(u_xlat55);
    u_xlat19.xyz = u_xlat19.xyz * vec3(u_xlat55);
    u_xlat16_22.xyz = u_xlat21.xyz * vec3(u_xlat61) + (-u_xlat19.xyz);
    u_xlat16_64 = dot(u_xlat16_22.xyz, u_xlat16_22.xyz);
    u_xlat16_64 = inversesqrt(u_xlat16_64);
    u_xlat16_22.xyz = u_xlat16_22.xyz * vec3(u_xlat16_64);
    u_xlat16_22.x = dot(u_xlat4.xyz, u_xlat16_22.xyz);
    u_xlat16_22.x = max(u_xlat16_22.x, 0.0);
    u_xlat16_22.x = log2(u_xlat16_22.x);
    u_xlat16_41 = _Shininess * 128.0;
    u_xlat16_22.x = u_xlat16_22.x * u_xlat16_41;
    u_xlat16_22.x = exp2(u_xlat16_22.x);
    u_xlat16_22.x = min(u_xlat16_22.x, 1.0);
    u_xlat16_22.x = u_xlat16_22.x * u_xlat16_6.x;
    u_xlat16_14.xyz = u_xlat16_22.xxx * unity_LightColor[0].xyz;
    u_xlat16_14.xyz = (bool(u_xlatb2)) ? u_xlat16_14.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_14.xyz = (bool(u_xlatb5)) ? u_xlat16_14.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_18.xyz = u_xlat1.xyz * vec3(u_xlat58) + (-u_xlat19.xyz);
    u_xlat16_22.x = dot(u_xlat16_18.xyz, u_xlat16_18.xyz);
    u_xlat16_22.x = inversesqrt(u_xlat16_22.x);
    u_xlat16_18.xyz = u_xlat16_22.xxx * u_xlat16_18.xyz;
    u_xlat16_22.x = dot(u_xlat4.xyz, u_xlat16_18.xyz);
    u_xlat16_22.x = max(u_xlat16_22.x, 0.0);
    u_xlat16_22.x = log2(u_xlat16_22.x);
    u_xlat16_22.x = u_xlat16_22.x * u_xlat16_41;
    u_xlat16_22.x = exp2(u_xlat16_22.x);
    u_xlat16_22.x = min(u_xlat16_22.x, 1.0);
    u_xlat16_3.x = u_xlat16_22.x * u_xlat16_3.x;
    u_xlat16_3.xyw = u_xlat16_3.xxx * unity_LightColor[1].xyz + u_xlat16_14.xyz;
    u_xlat16_3.xyw = (bool(u_xlatb0)) ? u_xlat16_3.xyw : u_xlat16_14.xyz;
    u_xlat16_3.xyw = (bool(u_xlatb43)) ? u_xlat16_3.xyw : u_xlat16_14.xyz;
    u_xlat16_14.xyz = u_xlat8.xyz * vec3(u_xlat62) + (-u_xlat19.xyz);
    u_xlat16_6.x = dot(u_xlat16_14.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_14.xyz = u_xlat16_6.xxx * u_xlat16_14.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_25.x;
    u_xlat16_14.xyz = u_xlat16_6.xxx * unity_LightColor[2].xyz + u_xlat16_3.xyw;
    u_xlat16_14.xyz = (bool(u_xlatb65)) ? u_xlat16_14.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb9)) ? u_xlat16_14.xyz : u_xlat16_3.xyw;
    u_xlat16_14.xyz = u_xlat28.xyz * vec3(u_xlat10) + (-u_xlat19.xyz);
    u_xlat16_6.x = dot(u_xlat16_14.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_14.xyz = u_xlat16_6.xxx * u_xlat16_14.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_44;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[3].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb29)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb48)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_6.xyz = u_xlat11.xyz * vec3(u_xlat67) + (-u_xlat19.xyz);
    u_xlat16_64 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_64 = inversesqrt(u_xlat16_64);
    u_xlat16_6.xyz = u_xlat16_6.xyz * vec3(u_xlat16_64);
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_63;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[4].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb68)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb12)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_6.xyz = u_xlat31.xyz * vec3(u_xlat13) + (-u_xlat19.xyz);
    u_xlat16_63 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_63 = inversesqrt(u_xlat16_63);
    u_xlat16_6.xyz = vec3(u_xlat16_63) * u_xlat16_6.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_7.x;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[5].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb32)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb51)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_6.xyz = u_xlat15.xyz * vec3(u_xlat70) + (-u_xlat19.xyz);
    u_xlat16_14.xyz = u_xlat35.xyz * vec3(u_xlat17) + (-u_xlat19.xyz);
    u_xlat16_63 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_63 = inversesqrt(u_xlat16_63);
    u_xlat16_6.xyz = vec3(u_xlat16_63) * u_xlat16_6.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_26.x;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[6].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb72)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb16)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_6.x = dot(u_xlat16_14.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_6.xyz = u_xlat16_6.xxx * u_xlat16_14.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_41 = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_41 = exp2(u_xlat16_41);
    u_xlat16_41 = min(u_xlat16_41, 1.0);
    u_xlat16_41 = u_xlat16_41 * u_xlat16_45;
    u_xlat16_6.xyz = vec3(u_xlat16_41) * unity_LightColor[7].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb36)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyz = (bool(u_xlatb24)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    vs_COLOR1.xyz = u_xlat16_3.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    SV_Target0.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "POINT" }
"// 5241 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "POINT" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	mediump vec4 unity_LightAtten[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
bool u_xlatb7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec3 u_xlat10;
vec3 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec3 u_xlat13;
vec3 u_xlat14;
mediump vec3 u_xlat16_15;
vec3 u_xlat16;
bool u_xlatb16;
vec3 u_xlat17;
vec3 u_xlat18;
mediump vec3 u_xlat16_19;
vec3 u_xlat20;
vec3 u_xlat22;
bool u_xlatb22;
mediump vec3 u_xlat16_25;
mediump vec3 u_xlat16_26;
vec3 u_xlat27;
mediump vec3 u_xlat16_28;
vec3 u_xlat29;
bool u_xlatb29;
vec3 u_xlat31;
vec3 u_xlat32;
bool u_xlatb32;
float u_xlat36;
bool u_xlatb36;
float u_xlat42;
bool u_xlatb42;
mediump float u_xlat16_46;
mediump float u_xlat16_48;
bool u_xlatb49;
float u_xlat52;
float u_xlat56;
float u_xlat61;
bool u_xlatb61;
float u_xlat62;
bool u_xlatb62;
float u_xlat63;
int u_xlati63;
bool u_xlatb63;
bool u_xlatb64;
mediump float u_xlat16_65;
mediump float u_xlat16_66;
mediump float u_xlat16_68;
float u_xlat69;
float u_xlat70;
bool u_xlatb70;
bool u_xlatb72;
float u_xlat73;
bool u_xlatb73;
float u_xlat74;
bool u_xlatb76;
float u_xlat77;
bool u_xlatb77;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat20.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat20.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat20.xyz;
    u_xlat20.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat20.xyz;
    u_xlat20.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat20.xyz;
    u_xlat20.xyz = u_xlat20.xyz * in_POSITION0.yyy;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat1.xyz;
    u_xlat20.xyz = u_xlat1.xyz * in_POSITION0.xxx + u_xlat20.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat1.xyz;
    u_xlat20.xyz = u_xlat1.xyz * in_POSITION0.zzz + u_xlat20.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat1.xyz;
    u_xlat20.xyz = u_xlat20.xyz + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat20.xyz) * unity_LightPosition[1].www + unity_LightPosition[1].xyz;
    u_xlat61 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat2.x = max(u_xlat61, 9.99999997e-07);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat22.xyz = u_xlat1.xyz * u_xlat2.xxx;
    u_xlat3.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].yyy;
    u_xlat3.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].www + u_xlat3.xyz;
    u_xlat3.x = dot(u_xlat3.xyz, in_NORMAL0.xyz);
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].www + u_xlat4.xyz;
    u_xlat3.y = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].www + u_xlat4.xyz;
    u_xlat3.z = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat63 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat63 = inversesqrt(u_xlat63);
    u_xlat3.xyz = vec3(u_xlat63) * u_xlat3.xyz;
    u_xlat16_5.x = dot(u_xlat3.xyz, u_xlat22.xyz);
    u_xlat16_5.x = max(u_xlat16_5.x, 0.0);
    u_xlat16_25.xyz = u_xlat16_5.xxx * _Color.xyz;
    u_xlatb22 = 0.0<u_xlat16_5.x;
    u_xlat16_5.xyz = u_xlat16_25.xyz * unity_LightColor[1].xyz;
    u_xlatb42 = unity_LightPosition[1].w!=0.0;
    u_xlatb62 = unity_LightAtten[1].w<u_xlat61;
    u_xlat61 = unity_LightAtten[1].z * u_xlat61 + 1.0;
    u_xlat61 = float(1.0) / u_xlat61;
    u_xlat61 = u_xlat61 * 0.5;
    u_xlatb42 = u_xlatb62 && u_xlatb42;
    u_xlat16_65 = (u_xlatb42) ? 0.0 : u_xlat61;
    u_xlat16_5.xyz = vec3(u_xlat16_65) * u_xlat16_5.xyz;
    u_xlat16_5.xyz = min(u_xlat16_5.xyz, vec3(1.0, 1.0, 1.0));
    u_xlatb61 = unity_LightPosition[0].w!=0.0;
    u_xlat4.xyz = (-u_xlat20.xyz) * unity_LightPosition[0].www + unity_LightPosition[0].xyz;
    u_xlat42 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlatb62 = unity_LightAtten[0].w<u_xlat42;
    u_xlatb61 = u_xlatb61 && u_xlatb62;
    u_xlat62 = unity_LightAtten[0].z * u_xlat42 + 1.0;
    u_xlat42 = max(u_xlat42, 9.99999997e-07);
    u_xlat42 = inversesqrt(u_xlat42);
    u_xlat62 = float(1.0) / u_xlat62;
    u_xlat62 = u_xlat62 * 0.5;
    u_xlat16_6.x = (u_xlatb61) ? 0.0 : u_xlat62;
    u_xlat7.xyz = vec3(u_xlat42) * u_xlat4.xyz;
    u_xlat16_26.x = dot(u_xlat3.xyz, u_xlat7.xyz);
    u_xlat16_26.x = max(u_xlat16_26.x, 0.0);
    u_xlat16_8.xyz = u_xlat16_26.xxx * _Color.xyz;
    u_xlatb61 = 0.0<u_xlat16_26.x;
    u_xlat16_26.xyz = u_xlat16_8.xyz * unity_LightColor[0].xyz;
    u_xlat16_26.xyz = u_xlat16_6.xxx * u_xlat16_26.xyz;
    u_xlat16_26.xyz = min(u_xlat16_26.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_8.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_26.xyz = u_xlat16_26.xyz + u_xlat16_8.xyz;
    u_xlatb62 = 0<unity_VertexLightParams.x;
    u_xlat16_26.xyz = (bool(u_xlatb62)) ? u_xlat16_26.xyz : u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_26.xyz;
    u_xlati63 = u_xlatb62 ? 1 : int(0);
    u_xlatb64 = u_xlati63<unity_VertexLightParams.x;
    u_xlati63 = (u_xlatb64) ? 2 : u_xlati63;
    u_xlat16_5.xyz = (bool(u_xlatb64)) ? u_xlat16_5.xyz : u_xlat16_26.xyz;
    u_xlatb7 = unity_LightPosition[2].w!=0.0;
    u_xlat27.xyz = (-u_xlat20.xyz) * unity_LightPosition[2].www + unity_LightPosition[2].xyz;
    u_xlat9 = dot(u_xlat27.xyz, u_xlat27.xyz);
    u_xlatb29 = unity_LightAtten[2].w<u_xlat9;
    u_xlatb7 = u_xlatb7 && u_xlatb29;
    u_xlat29.x = unity_LightAtten[2].z * u_xlat9 + 1.0;
    u_xlat9 = max(u_xlat9, 9.99999997e-07);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat29.x = float(1.0) / u_xlat29.x;
    u_xlat29.x = u_xlat29.x * 0.5;
    u_xlat16_26.x = (u_xlatb7) ? 0.0 : u_xlat29.x;
    u_xlat29.xyz = u_xlat27.xyz * vec3(u_xlat9);
    u_xlat16_46 = dot(u_xlat3.xyz, u_xlat29.xyz);
    u_xlat16_46 = max(u_xlat16_46, 0.0);
    u_xlat16_8.xyz = vec3(u_xlat16_46) * _Color.xyz;
    u_xlatb7 = 0.0<u_xlat16_46;
    u_xlat16_8.xyz = u_xlat16_8.xyz * unity_LightColor[2].xyz;
    u_xlat16_8.xyz = u_xlat16_26.xxx * u_xlat16_8.xyz;
    u_xlat16_8.xyz = min(u_xlat16_8.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_8.xyz = u_xlat16_5.xyz + u_xlat16_8.xyz;
    u_xlatb29 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb29 = u_xlatb64 && u_xlatb29;
    u_xlat16_5.xyz = (bool(u_xlatb29)) ? u_xlat16_8.xyz : u_xlat16_5.xyz;
    u_xlatb49 = unity_LightPosition[3].w!=0.0;
    u_xlat10.xyz = (-u_xlat20.xyz) * unity_LightPosition[3].www + unity_LightPosition[3].xyz;
    u_xlat69 = dot(u_xlat10.xyz, u_xlat10.xyz);
    u_xlatb70 = unity_LightAtten[3].w<u_xlat69;
    u_xlatb49 = u_xlatb49 && u_xlatb70;
    u_xlat70 = unity_LightAtten[3].z * u_xlat69 + 1.0;
    u_xlat69 = max(u_xlat69, 9.99999997e-07);
    u_xlat69 = inversesqrt(u_xlat69);
    u_xlat70 = float(1.0) / u_xlat70;
    u_xlat70 = u_xlat70 * 0.5;
    u_xlat16_46 = (u_xlatb49) ? 0.0 : u_xlat70;
    u_xlat11.xyz = vec3(u_xlat69) * u_xlat10.xyz;
    u_xlat16_66 = dot(u_xlat3.xyz, u_xlat11.xyz);
    u_xlat16_66 = max(u_xlat16_66, 0.0);
    u_xlat16_8.xyz = vec3(u_xlat16_66) * _Color.xyz;
    u_xlatb49 = 0.0<u_xlat16_66;
    u_xlat16_8.xyz = u_xlat16_8.xyz * unity_LightColor[3].xyz;
    u_xlat16_8.xyz = vec3(u_xlat16_46) * u_xlat16_8.xyz;
    u_xlat16_8.xyz = min(u_xlat16_8.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_8.xyz = u_xlat16_5.xyz + u_xlat16_8.xyz;
    u_xlati63 = (u_xlatb29) ? 3 : u_xlati63;
    u_xlatb70 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb70 = u_xlatb29 && u_xlatb70;
    u_xlat16_5.xyz = (bool(u_xlatb70)) ? u_xlat16_8.xyz : u_xlat16_5.xyz;
    u_xlatb11 = unity_LightPosition[4].w!=0.0;
    u_xlat31.xyz = (-u_xlat20.xyz) * unity_LightPosition[4].www + unity_LightPosition[4].xyz;
    u_xlat12 = dot(u_xlat31.xyz, u_xlat31.xyz);
    u_xlatb32 = unity_LightAtten[4].w<u_xlat12;
    u_xlatb11 = u_xlatb11 && u_xlatb32;
    u_xlat32.x = unity_LightAtten[4].z * u_xlat12 + 1.0;
    u_xlat12 = max(u_xlat12, 9.99999997e-07);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat32.x = float(1.0) / u_xlat32.x;
    u_xlat32.x = u_xlat32.x * 0.5;
    u_xlat16_66 = (u_xlatb11) ? 0.0 : u_xlat32.x;
    u_xlat32.xyz = u_xlat31.xyz * vec3(u_xlat12);
    u_xlat16_8.x = dot(u_xlat3.xyz, u_xlat32.xyz);
    u_xlat16_8.x = max(u_xlat16_8.x, 0.0);
    u_xlat16_28.xyz = u_xlat16_8.xxx * _Color.xyz;
    u_xlatb11 = 0.0<u_xlat16_8.x;
    u_xlat16_8.xyz = u_xlat16_28.xyz * unity_LightColor[4].xyz;
    u_xlat16_8.xyz = vec3(u_xlat16_66) * u_xlat16_8.xyz;
    u_xlat16_8.xyz = min(u_xlat16_8.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_8.xyz = u_xlat16_5.xyz + u_xlat16_8.xyz;
    u_xlati63 = (u_xlatb70) ? 4 : u_xlati63;
    u_xlatb32 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb32 = u_xlatb70 && u_xlatb32;
    u_xlat16_5.xyz = (bool(u_xlatb32)) ? u_xlat16_8.xyz : u_xlat16_5.xyz;
    u_xlat13.xyz = (-u_xlat20.xyz) * unity_LightPosition[5].www + unity_LightPosition[5].xyz;
    u_xlat52 = dot(u_xlat13.xyz, u_xlat13.xyz);
    u_xlatb72 = unity_LightAtten[5].w<u_xlat52;
    u_xlatb73 = unity_LightPosition[5].w!=0.0;
    u_xlatb72 = u_xlatb72 && u_xlatb73;
    u_xlat73 = unity_LightAtten[5].z * u_xlat52 + 1.0;
    u_xlat52 = max(u_xlat52, 9.99999997e-07);
    u_xlat52 = inversesqrt(u_xlat52);
    u_xlat73 = float(1.0) / u_xlat73;
    u_xlat73 = u_xlat73 * 0.5;
    u_xlat16_8.x = (u_xlatb72) ? 0.0 : u_xlat73;
    u_xlat14.xyz = vec3(u_xlat52) * u_xlat13.xyz;
    u_xlat16_28.x = dot(u_xlat3.xyz, u_xlat14.xyz);
    u_xlat16_28.x = max(u_xlat16_28.x, 0.0);
    u_xlat16_15.xyz = u_xlat16_28.xxx * _Color.xyz;
    u_xlatb72 = 0.0<u_xlat16_28.x;
    u_xlat16_28.xyz = u_xlat16_15.xyz * unity_LightColor[5].xyz;
    u_xlat16_28.xyz = u_xlat16_8.xxx * u_xlat16_28.xyz;
    u_xlat16_28.xyz = min(u_xlat16_28.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_28.xyz = u_xlat16_5.xyz + u_xlat16_28.xyz;
    u_xlati63 = (u_xlatb32) ? 5 : u_xlati63;
    u_xlatb73 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb73 = u_xlatb32 && u_xlatb73;
    u_xlat16_5.xyz = (bool(u_xlatb73)) ? u_xlat16_28.xyz : u_xlat16_5.xyz;
    u_xlat14.xyz = (-u_xlat20.xyz) * unity_LightPosition[6].www + unity_LightPosition[6].xyz;
    u_xlat74 = dot(u_xlat14.xyz, u_xlat14.xyz);
    u_xlatb16 = unity_LightAtten[6].w<u_xlat74;
    u_xlatb36 = unity_LightPosition[6].w!=0.0;
    u_xlatb16 = u_xlatb16 && u_xlatb36;
    u_xlat36 = unity_LightAtten[6].z * u_xlat74 + 1.0;
    u_xlat74 = max(u_xlat74, 9.99999997e-07);
    u_xlat74 = inversesqrt(u_xlat74);
    u_xlat36 = float(1.0) / u_xlat36;
    u_xlat36 = u_xlat36 * 0.5;
    u_xlat16_28.x = (u_xlatb16) ? 0.0 : u_xlat36;
    u_xlat16.xyz = vec3(u_xlat74) * u_xlat14.xyz;
    u_xlat16_48 = dot(u_xlat3.xyz, u_xlat16.xyz);
    u_xlat16_48 = max(u_xlat16_48, 0.0);
    u_xlat16_15.xyz = vec3(u_xlat16_48) * _Color.xyz;
    u_xlatb16 = 0.0<u_xlat16_48;
    u_xlat16_15.xyz = u_xlat16_15.xyz * unity_LightColor[6].xyz;
    u_xlat16_15.xyz = u_xlat16_28.xxx * u_xlat16_15.xyz;
    u_xlat16_15.xyz = min(u_xlat16_15.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_15.xyz = u_xlat16_5.xyz + u_xlat16_15.xyz;
    u_xlati63 = (u_xlatb73) ? 6 : u_xlati63;
    u_xlatb36 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb36 = u_xlatb73 && u_xlatb36;
    u_xlat16_5.xyz = (bool(u_xlatb36)) ? u_xlat16_15.xyz : u_xlat16_5.xyz;
    u_xlat17.xyz = (-u_xlat20.xyz) * unity_LightPosition[7].www + unity_LightPosition[7].xyz;
    u_xlat56 = dot(u_xlat17.xyz, u_xlat17.xyz);
    u_xlatb76 = unity_LightAtten[7].w<u_xlat56;
    u_xlatb77 = unity_LightPosition[7].w!=0.0;
    u_xlatb76 = u_xlatb76 && u_xlatb77;
    u_xlat77 = unity_LightAtten[7].z * u_xlat56 + 1.0;
    u_xlat56 = max(u_xlat56, 9.99999997e-07);
    u_xlat56 = inversesqrt(u_xlat56);
    u_xlat77 = float(1.0) / u_xlat77;
    u_xlat77 = u_xlat77 * 0.5;
    u_xlat16_48 = (u_xlatb76) ? 0.0 : u_xlat77;
    u_xlat18.xyz = vec3(u_xlat56) * u_xlat17.xyz;
    u_xlat16_68 = dot(u_xlat3.xyz, u_xlat18.xyz);
    u_xlat16_68 = max(u_xlat16_68, 0.0);
    u_xlat16_15.xyz = vec3(u_xlat16_68) * _Color.xyz;
    u_xlatb76 = 0.0<u_xlat16_68;
    u_xlat16_15.xyz = u_xlat16_15.xyz * unity_LightColor[7].xyz;
    u_xlat16_15.xyz = vec3(u_xlat16_48) * u_xlat16_15.xyz;
    u_xlat16_15.xyz = min(u_xlat16_15.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_15.xyz = u_xlat16_5.xyz + u_xlat16_15.xyz;
    u_xlati63 = (u_xlatb36) ? 7 : u_xlati63;
    u_xlatb63 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb63 = u_xlatb63 && u_xlatb36;
    vs_COLOR0.xyz = (bool(u_xlatb63)) ? u_xlat16_15.xyz : u_xlat16_5.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    u_xlat77 = dot(u_xlat20.xyz, u_xlat20.xyz);
    u_xlat77 = inversesqrt(u_xlat77);
    u_xlat20.xyz = u_xlat20.xyz * vec3(u_xlat77);
    u_xlat16_5.xyz = u_xlat4.xyz * vec3(u_xlat42) + (-u_xlat20.xyz);
    u_xlat16_68 = dot(u_xlat16_5.xyz, u_xlat16_5.xyz);
    u_xlat16_68 = inversesqrt(u_xlat16_68);
    u_xlat16_5.xyz = u_xlat16_5.xyz * vec3(u_xlat16_68);
    u_xlat16_5.x = dot(u_xlat3.xyz, u_xlat16_5.xyz);
    u_xlat16_5.x = max(u_xlat16_5.x, 0.0);
    u_xlat16_5.x = log2(u_xlat16_5.x);
    u_xlat16_25.x = _Shininess * 128.0;
    u_xlat16_5.x = u_xlat16_5.x * u_xlat16_25.x;
    u_xlat16_5.x = exp2(u_xlat16_5.x);
    u_xlat16_5.x = min(u_xlat16_5.x, 1.0);
    u_xlat16_5.x = u_xlat16_5.x * u_xlat16_6.x;
    u_xlat16_15.xyz = u_xlat16_5.xxx * unity_LightColor[0].xyz;
    u_xlat16_15.xyz = (bool(u_xlatb61)) ? u_xlat16_15.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_15.xyz = (bool(u_xlatb62)) ? u_xlat16_15.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_19.xyz = u_xlat1.xyz * u_xlat2.xxx + (-u_xlat20.xyz);
    u_xlat16_5.x = dot(u_xlat16_19.xyz, u_xlat16_19.xyz);
    u_xlat16_5.x = inversesqrt(u_xlat16_5.x);
    u_xlat16_19.xyz = u_xlat16_5.xxx * u_xlat16_19.xyz;
    u_xlat16_5.x = dot(u_xlat3.xyz, u_xlat16_19.xyz);
    u_xlat16_5.x = max(u_xlat16_5.x, 0.0);
    u_xlat16_5.x = log2(u_xlat16_5.x);
    u_xlat16_5.x = u_xlat16_5.x * u_xlat16_25.x;
    u_xlat16_5.x = exp2(u_xlat16_5.x);
    u_xlat16_5.x = min(u_xlat16_5.x, 1.0);
    u_xlat16_5.x = u_xlat16_5.x * u_xlat16_65;
    u_xlat16_5.xzw = u_xlat16_5.xxx * unity_LightColor[1].xyz + u_xlat16_15.xyz;
    u_xlat16_5.xzw = (bool(u_xlatb22)) ? u_xlat16_5.xzw : u_xlat16_15.xyz;
    u_xlat16_5.xzw = (bool(u_xlatb64)) ? u_xlat16_5.xzw : u_xlat16_15.xyz;
    u_xlat16_15.xyz = u_xlat27.xyz * vec3(u_xlat9) + (-u_xlat20.xyz);
    u_xlat16_6.x = dot(u_xlat16_15.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_15.xyz = u_xlat16_6.xxx * u_xlat16_15.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_26.x;
    u_xlat16_15.xyz = u_xlat16_6.xxx * unity_LightColor[2].xyz + u_xlat16_5.xzw;
    u_xlat16_15.xyz = (bool(u_xlatb7)) ? u_xlat16_15.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb29)) ? u_xlat16_15.xyz : u_xlat16_5.xzw;
    u_xlat16_15.xyz = u_xlat10.xyz * vec3(u_xlat69) + (-u_xlat20.xyz);
    u_xlat16_6.x = dot(u_xlat16_15.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_15.xyz = u_xlat16_6.xxx * u_xlat16_15.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_46;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[3].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb49)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb70)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_6.xyz = u_xlat31.xyz * vec3(u_xlat12) + (-u_xlat20.xyz);
    u_xlat16_68 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_68 = inversesqrt(u_xlat16_68);
    u_xlat16_6.xyz = u_xlat16_6.xyz * vec3(u_xlat16_68);
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_66;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[4].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb11)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb32)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_6.xyz = u_xlat13.xyz * vec3(u_xlat52) + (-u_xlat20.xyz);
    u_xlat16_66 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_66 = inversesqrt(u_xlat16_66);
    u_xlat16_6.xyz = vec3(u_xlat16_66) * u_xlat16_6.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_8.x;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[5].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb72)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb73)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_6.xyz = u_xlat14.xyz * vec3(u_xlat74) + (-u_xlat20.xyz);
    u_xlat16_15.xyz = u_xlat17.xyz * vec3(u_xlat56) + (-u_xlat20.xyz);
    u_xlat16_66 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_66 = inversesqrt(u_xlat16_66);
    u_xlat16_6.xyz = vec3(u_xlat16_66) * u_xlat16_6.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_28.x;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[6].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb16)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb36)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_6.x = dot(u_xlat16_15.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_6.xyz = u_xlat16_6.xxx * u_xlat16_15.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_25.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_25.x = exp2(u_xlat16_25.x);
    u_xlat16_25.x = min(u_xlat16_25.x, 1.0);
    u_xlat16_25.x = u_xlat16_25.x * u_xlat16_48;
    u_xlat16_6.xyz = u_xlat16_25.xxx * unity_LightColor[7].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb76)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xyz = (bool(u_xlatb63)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    vs_COLOR1.xyz = u_xlat16_5.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat1.wwww + u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    SV_Target0.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "POINT" "STEREO_MULTIVIEW_ON" }
"// 5742 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SPOT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	mediump vec4 unity_LightAtten[8];
uniform 	vec4 unity_SpotDirection[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec3 u_xlat3;
bool u_xlatb3;
vec3 u_xlat4;
bool u_xlatb4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump float u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
bool u_xlatb15;
mediump vec3 u_xlat16_19;
mediump vec3 u_xlat16_20;
float u_xlat33;
int u_xlati33;
bool u_xlatb33;
float u_xlat34;
bool u_xlatb34;
float u_xlat35;
bool u_xlatb35;
float u_xlat36;
bool u_xlatb36;
mediump float u_xlat16_40;
mediump float u_xlat16_42;
void main()
{
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat0.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat1.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat2.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat3.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].www + u_xlat4.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].www + u_xlat5.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].yyy;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].xxx + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].zzz + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].www + u_xlat6.xyz;
    u_xlat1.xyz = u_xlat1.xyz * in_POSITION0.yyy;
    u_xlat0.xyz = u_xlat0.xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat2.xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat3.xyz + u_xlat0.xyz;
    u_xlat1.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat1.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat1.z = dot(u_xlat6.xyz, in_NORMAL0.xyz);
    u_xlat33 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat1.xyz = vec3(u_xlat33) * u_xlat1.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat2.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_40 = _Shininess * 128.0;
    u_xlatb33 = 0<unity_VertexLightParams.x;
    if(u_xlatb33){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[0].www + unity_LightPosition[0].xyz;
        u_xlat33 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat34 = unity_LightAtten[0].z * u_xlat33 + 1.0;
        u_xlat34 = float(1.0) / u_xlat34;
        u_xlatb35 = unity_LightPosition[0].w!=0.0;
        u_xlatb36 = unity_LightAtten[0].w<u_xlat33;
        u_xlatb35 = u_xlatb35 && u_xlatb36;
        u_xlat16_8 = (u_xlatb35) ? 0.0 : u_xlat34;
        u_xlat33 = max(u_xlat33, 9.99999997e-07);
        u_xlat33 = inversesqrt(u_xlat33);
        u_xlat4.xyz = vec3(u_xlat33) * u_xlat3.xyz;
        u_xlat34 = dot(u_xlat4.xyz, unity_SpotDirection[0].xyz);
        u_xlat34 = max(u_xlat34, 0.0);
        u_xlat16_19.x = u_xlat34 + (-unity_LightAtten[0].x);
        u_xlat16_19.x = u_xlat16_19.x * unity_LightAtten[0].y;
        u_xlat16_19.x = clamp(u_xlat16_19.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_19.x * u_xlat16_8;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_19.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_19.x = max(u_xlat16_19.x, 0.0);
        u_xlat16_9.xyz = u_xlat16_19.xxx * _Color.xyz;
        u_xlat16_9.xyz = u_xlat16_9.xyz * unity_LightColor[0].xyz;
        u_xlatb34 = 0.0<u_xlat16_19.x;
        u_xlat16_19.xyz = u_xlat3.xyz * vec3(u_xlat33) + (-u_xlat2.xyz);
        u_xlat16_42 = dot(u_xlat16_19.xyz, u_xlat16_19.xyz);
        u_xlat16_42 = inversesqrt(u_xlat16_42);
        u_xlat16_19.xyz = u_xlat16_19.xyz * vec3(u_xlat16_42);
        u_xlat16_19.x = dot(u_xlat1.xyz, u_xlat16_19.xyz);
        u_xlat16_19.x = max(u_xlat16_19.x, 0.0);
        u_xlat16_19.x = log2(u_xlat16_19.x);
        u_xlat16_19.x = u_xlat16_40 * u_xlat16_19.x;
        u_xlat16_19.x = exp2(u_xlat16_19.x);
        u_xlat16_19.x = min(u_xlat16_19.x, 1.0);
        u_xlat16_19.x = u_xlat16_19.x * u_xlat16_8;
        u_xlat16_19.xyz = u_xlat16_19.xxx * unity_LightColor[0].xyz;
        u_xlat16_19.xyz = (bool(u_xlatb34)) ? u_xlat16_19.xyz : vec3(0.0, 0.0, 0.0);
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_9.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati33 = 1;
    } else {
        u_xlat16_19.x = float(0.0);
        u_xlat16_19.y = float(0.0);
        u_xlat16_19.z = float(0.0);
        u_xlati33 = 0;
    }
    u_xlatb34 = u_xlati33<unity_VertexLightParams.x;
    if(u_xlatb34){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[1].www + unity_LightPosition[1].xyz;
        u_xlat35 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat36 = unity_LightAtten[1].z * u_xlat35 + 1.0;
        u_xlat36 = float(1.0) / u_xlat36;
        u_xlatb4 = unity_LightPosition[1].w!=0.0;
        u_xlatb15 = unity_LightAtten[1].w<u_xlat35;
        u_xlatb4 = u_xlatb15 && u_xlatb4;
        u_xlat16_8 = (u_xlatb4) ? 0.0 : u_xlat36;
        u_xlat35 = max(u_xlat35, 9.99999997e-07);
        u_xlat35 = inversesqrt(u_xlat35);
        u_xlat4.xyz = vec3(u_xlat35) * u_xlat3.xyz;
        u_xlat36 = dot(u_xlat4.xyz, unity_SpotDirection[1].xyz);
        u_xlat36 = max(u_xlat36, 0.0);
        u_xlat16_9.x = u_xlat36 + (-unity_LightAtten[1].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[1].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[1].xyz;
        u_xlatb36 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat35) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[1].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb36)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati33 = 2;
    }
    u_xlatb35 = u_xlati33<unity_VertexLightParams.x;
    u_xlatb34 = u_xlatb34 && u_xlatb35;
    if(u_xlatb34){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[2].www + unity_LightPosition[2].xyz;
        u_xlat35 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat36 = unity_LightAtten[2].z * u_xlat35 + 1.0;
        u_xlat36 = float(1.0) / u_xlat36;
        u_xlatb4 = unity_LightPosition[2].w!=0.0;
        u_xlatb15 = unity_LightAtten[2].w<u_xlat35;
        u_xlatb4 = u_xlatb15 && u_xlatb4;
        u_xlat16_8 = (u_xlatb4) ? 0.0 : u_xlat36;
        u_xlat35 = max(u_xlat35, 9.99999997e-07);
        u_xlat35 = inversesqrt(u_xlat35);
        u_xlat4.xyz = vec3(u_xlat35) * u_xlat3.xyz;
        u_xlat36 = dot(u_xlat4.xyz, unity_SpotDirection[2].xyz);
        u_xlat36 = max(u_xlat36, 0.0);
        u_xlat16_9.x = u_xlat36 + (-unity_LightAtten[2].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[2].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[2].xyz;
        u_xlatb36 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat35) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[2].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb36)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati33 = 3;
    }
    u_xlatb35 = u_xlati33<unity_VertexLightParams.x;
    u_xlatb34 = u_xlatb34 && u_xlatb35;
    if(u_xlatb34){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[3].www + unity_LightPosition[3].xyz;
        u_xlat35 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat36 = unity_LightAtten[3].z * u_xlat35 + 1.0;
        u_xlat36 = float(1.0) / u_xlat36;
        u_xlatb4 = unity_LightPosition[3].w!=0.0;
        u_xlatb15 = unity_LightAtten[3].w<u_xlat35;
        u_xlatb4 = u_xlatb15 && u_xlatb4;
        u_xlat16_8 = (u_xlatb4) ? 0.0 : u_xlat36;
        u_xlat35 = max(u_xlat35, 9.99999997e-07);
        u_xlat35 = inversesqrt(u_xlat35);
        u_xlat4.xyz = vec3(u_xlat35) * u_xlat3.xyz;
        u_xlat36 = dot(u_xlat4.xyz, unity_SpotDirection[3].xyz);
        u_xlat36 = max(u_xlat36, 0.0);
        u_xlat16_9.x = u_xlat36 + (-unity_LightAtten[3].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[3].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[3].xyz;
        u_xlatb36 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat35) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[3].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb36)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati33 = 4;
    }
    u_xlatb35 = u_xlati33<unity_VertexLightParams.x;
    u_xlatb34 = u_xlatb34 && u_xlatb35;
    if(u_xlatb34){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[4].www + unity_LightPosition[4].xyz;
        u_xlat35 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat36 = unity_LightAtten[4].z * u_xlat35 + 1.0;
        u_xlat36 = float(1.0) / u_xlat36;
        u_xlatb4 = unity_LightPosition[4].w!=0.0;
        u_xlatb15 = unity_LightAtten[4].w<u_xlat35;
        u_xlatb4 = u_xlatb15 && u_xlatb4;
        u_xlat16_8 = (u_xlatb4) ? 0.0 : u_xlat36;
        u_xlat35 = max(u_xlat35, 9.99999997e-07);
        u_xlat35 = inversesqrt(u_xlat35);
        u_xlat4.xyz = vec3(u_xlat35) * u_xlat3.xyz;
        u_xlat36 = dot(u_xlat4.xyz, unity_SpotDirection[4].xyz);
        u_xlat36 = max(u_xlat36, 0.0);
        u_xlat16_9.x = u_xlat36 + (-unity_LightAtten[4].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[4].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[4].xyz;
        u_xlatb36 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat35) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[4].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb36)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati33 = 5;
    }
    u_xlatb35 = u_xlati33<unity_VertexLightParams.x;
    u_xlatb34 = u_xlatb34 && u_xlatb35;
    if(u_xlatb34){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[5].www + unity_LightPosition[5].xyz;
        u_xlat35 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat36 = unity_LightAtten[5].z * u_xlat35 + 1.0;
        u_xlat36 = float(1.0) / u_xlat36;
        u_xlatb4 = unity_LightPosition[5].w!=0.0;
        u_xlatb15 = unity_LightAtten[5].w<u_xlat35;
        u_xlatb4 = u_xlatb15 && u_xlatb4;
        u_xlat16_8 = (u_xlatb4) ? 0.0 : u_xlat36;
        u_xlat35 = max(u_xlat35, 9.99999997e-07);
        u_xlat35 = inversesqrt(u_xlat35);
        u_xlat4.xyz = vec3(u_xlat35) * u_xlat3.xyz;
        u_xlat36 = dot(u_xlat4.xyz, unity_SpotDirection[5].xyz);
        u_xlat36 = max(u_xlat36, 0.0);
        u_xlat16_9.x = u_xlat36 + (-unity_LightAtten[5].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[5].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[5].xyz;
        u_xlatb36 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat35) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[5].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb36)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati33 = 6;
    }
    u_xlatb35 = u_xlati33<unity_VertexLightParams.x;
    u_xlatb34 = u_xlatb34 && u_xlatb35;
    if(u_xlatb34){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[6].www + unity_LightPosition[6].xyz;
        u_xlat35 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat36 = unity_LightAtten[6].z * u_xlat35 + 1.0;
        u_xlat36 = float(1.0) / u_xlat36;
        u_xlatb4 = unity_LightPosition[6].w!=0.0;
        u_xlatb15 = unity_LightAtten[6].w<u_xlat35;
        u_xlatb4 = u_xlatb15 && u_xlatb4;
        u_xlat16_8 = (u_xlatb4) ? 0.0 : u_xlat36;
        u_xlat35 = max(u_xlat35, 9.99999997e-07);
        u_xlat35 = inversesqrt(u_xlat35);
        u_xlat4.xyz = vec3(u_xlat35) * u_xlat3.xyz;
        u_xlat36 = dot(u_xlat4.xyz, unity_SpotDirection[6].xyz);
        u_xlat36 = max(u_xlat36, 0.0);
        u_xlat16_9.x = u_xlat36 + (-unity_LightAtten[6].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[6].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[6].xyz;
        u_xlatb36 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat35) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[6].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb36)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati33 = 7;
    }
    u_xlatb33 = u_xlati33<unity_VertexLightParams.x;
    u_xlatb33 = u_xlatb33 && u_xlatb34;
    if(u_xlatb33){
        u_xlat0.xyz = (-u_xlat0.xyz) * unity_LightPosition[7].www + unity_LightPosition[7].xyz;
        u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
        u_xlat34 = unity_LightAtten[7].z * u_xlat33 + 1.0;
        u_xlat34 = float(1.0) / u_xlat34;
        u_xlatb35 = unity_LightPosition[7].w!=0.0;
        u_xlatb3 = unity_LightAtten[7].w<u_xlat33;
        u_xlatb35 = u_xlatb35 && u_xlatb3;
        u_xlat16_8 = (u_xlatb35) ? 0.0 : u_xlat34;
        u_xlat33 = max(u_xlat33, 9.99999997e-07);
        u_xlat33 = inversesqrt(u_xlat33);
        u_xlat3.xyz = vec3(u_xlat33) * u_xlat0.xyz;
        u_xlat34 = dot(u_xlat3.xyz, unity_SpotDirection[7].xyz);
        u_xlat34 = max(u_xlat34, 0.0);
        u_xlat16_9.x = u_xlat34 + (-unity_LightAtten[7].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[7].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat3.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[7].xyz;
        u_xlatb34 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat0.xyz * vec3(u_xlat33) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_40 = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_40 = exp2(u_xlat16_40);
        u_xlat16_40 = min(u_xlat16_40, 1.0);
        u_xlat16_40 = u_xlat16_40 * u_xlat16_8;
        u_xlat16_10.xyz = vec3(u_xlat16_40) * unity_LightColor[7].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb34)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
    }
    vs_COLOR1.xyz = u_xlat16_19.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_COLOR0.xyz = u_xlat16_7.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    SV_Target0.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SPOT" }
"// 5499 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SPOT" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	mediump vec4 unity_LightAtten[8];
uniform 	vec4 unity_SpotDirection[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
flat out highp uint vs_BLENDINDICES0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
bool u_xlatb3;
vec3 u_xlat4;
bool u_xlatb4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump float u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
vec3 u_xlat11;
bool u_xlatb14;
bool u_xlatb15;
mediump vec3 u_xlat16_19;
mediump vec3 u_xlat16_20;
bool u_xlatb26;
float u_xlat34;
int u_xlati34;
bool u_xlatb34;
float u_xlat35;
bool u_xlatb35;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
mediump float u_xlat16_40;
mediump float u_xlat16_42;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat11.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat11.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat11.xyz;
    u_xlat11.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat11.xyz;
    u_xlat11.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat11.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat1.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat2.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat3.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].www + u_xlat4.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].www + u_xlat5.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].yyy;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].xxx + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].zzz + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].www + u_xlat6.xyz;
    u_xlat1.xyz = u_xlat1.xyz * in_POSITION0.yyy;
    u_xlat11.xyz = u_xlat11.xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat11.xyz = u_xlat2.xyz * in_POSITION0.zzz + u_xlat11.xyz;
    u_xlat11.xyz = u_xlat3.xyz + u_xlat11.xyz;
    u_xlat1.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat1.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat1.z = dot(u_xlat6.xyz, in_NORMAL0.xyz);
    u_xlat34 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat34 = inversesqrt(u_xlat34);
    u_xlat1.xyz = vec3(u_xlat34) * u_xlat1.xyz;
    u_xlat34 = dot(u_xlat11.xyz, u_xlat11.xyz);
    u_xlat34 = inversesqrt(u_xlat34);
    u_xlat2.xyz = u_xlat11.xyz * vec3(u_xlat34);
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_40 = _Shininess * 128.0;
    u_xlatb34 = 0<unity_VertexLightParams.x;
    if(u_xlatb34){
        u_xlat3.xyz = (-u_xlat11.xyz) * unity_LightPosition[0].www + unity_LightPosition[0].xyz;
        u_xlat34 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat35 = unity_LightAtten[0].z * u_xlat34 + 1.0;
        u_xlat35 = float(1.0) / u_xlat35;
        u_xlatb36 = unity_LightPosition[0].w!=0.0;
        u_xlatb4 = unity_LightAtten[0].w<u_xlat34;
        u_xlatb36 = u_xlatb36 && u_xlatb4;
        u_xlat16_8 = (u_xlatb36) ? 0.0 : u_xlat35;
        u_xlat34 = max(u_xlat34, 9.99999997e-07);
        u_xlat34 = inversesqrt(u_xlat34);
        u_xlat4.xyz = vec3(u_xlat34) * u_xlat3.xyz;
        u_xlat35 = dot(u_xlat4.xyz, unity_SpotDirection[0].xyz);
        u_xlat35 = max(u_xlat35, 0.0);
        u_xlat16_19.x = u_xlat35 + (-unity_LightAtten[0].x);
        u_xlat16_19.x = u_xlat16_19.x * unity_LightAtten[0].y;
        u_xlat16_19.x = clamp(u_xlat16_19.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_19.x * u_xlat16_8;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_19.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_19.x = max(u_xlat16_19.x, 0.0);
        u_xlat16_9.xyz = u_xlat16_19.xxx * _Color.xyz;
        u_xlat16_9.xyz = u_xlat16_9.xyz * unity_LightColor[0].xyz;
        u_xlatb35 = 0.0<u_xlat16_19.x;
        u_xlat16_19.xyz = u_xlat3.xyz * vec3(u_xlat34) + (-u_xlat2.xyz);
        u_xlat16_42 = dot(u_xlat16_19.xyz, u_xlat16_19.xyz);
        u_xlat16_42 = inversesqrt(u_xlat16_42);
        u_xlat16_19.xyz = u_xlat16_19.xyz * vec3(u_xlat16_42);
        u_xlat16_19.x = dot(u_xlat1.xyz, u_xlat16_19.xyz);
        u_xlat16_19.x = max(u_xlat16_19.x, 0.0);
        u_xlat16_19.x = log2(u_xlat16_19.x);
        u_xlat16_19.x = u_xlat16_40 * u_xlat16_19.x;
        u_xlat16_19.x = exp2(u_xlat16_19.x);
        u_xlat16_19.x = min(u_xlat16_19.x, 1.0);
        u_xlat16_19.x = u_xlat16_19.x * u_xlat16_8;
        u_xlat16_19.xyz = u_xlat16_19.xxx * unity_LightColor[0].xyz;
        u_xlat16_19.xyz = (bool(u_xlatb35)) ? u_xlat16_19.xyz : vec3(0.0, 0.0, 0.0);
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_9.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 1;
    } else {
        u_xlat16_19.x = float(0.0);
        u_xlat16_19.y = float(0.0);
        u_xlat16_19.z = float(0.0);
        u_xlati34 = 0;
    }
    u_xlatb35 = u_xlati34<unity_VertexLightParams.x;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat11.xyz) * unity_LightPosition[1].www + unity_LightPosition[1].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[1].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[1].w!=0.0;
        u_xlatb26 = unity_LightAtten[1].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[1].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[1].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[1].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[1].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[1].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 2;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat11.xyz) * unity_LightPosition[2].www + unity_LightPosition[2].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[2].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[2].w!=0.0;
        u_xlatb26 = unity_LightAtten[2].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[2].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[2].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[2].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[2].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[2].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 3;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat11.xyz) * unity_LightPosition[3].www + unity_LightPosition[3].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[3].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[3].w!=0.0;
        u_xlatb26 = unity_LightAtten[3].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[3].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[3].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[3].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[3].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[3].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 4;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat11.xyz) * unity_LightPosition[4].www + unity_LightPosition[4].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[4].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[4].w!=0.0;
        u_xlatb26 = unity_LightAtten[4].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[4].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[4].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[4].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[4].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[4].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 5;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat11.xyz) * unity_LightPosition[5].www + unity_LightPosition[5].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[5].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[5].w!=0.0;
        u_xlatb26 = unity_LightAtten[5].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[5].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[5].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[5].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[5].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[5].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 6;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat11.xyz) * unity_LightPosition[6].www + unity_LightPosition[6].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[6].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[6].w!=0.0;
        u_xlatb26 = unity_LightAtten[6].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[6].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[6].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[6].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[6].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[6].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 7;
    }
    u_xlatb34 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb34 = u_xlatb34 && u_xlatb35;
    if(u_xlatb34){
        u_xlat11.xyz = (-u_xlat11.xyz) * unity_LightPosition[7].www + unity_LightPosition[7].xyz;
        u_xlat34 = dot(u_xlat11.xyz, u_xlat11.xyz);
        u_xlat35 = unity_LightAtten[7].z * u_xlat34 + 1.0;
        u_xlat35 = float(1.0) / u_xlat35;
        u_xlatb3 = unity_LightPosition[7].w!=0.0;
        u_xlatb14 = unity_LightAtten[7].w<u_xlat34;
        u_xlatb3 = u_xlatb14 && u_xlatb3;
        u_xlat16_8 = (u_xlatb3) ? 0.0 : u_xlat35;
        u_xlat34 = max(u_xlat34, 9.99999997e-07);
        u_xlat34 = inversesqrt(u_xlat34);
        u_xlat3.xyz = u_xlat11.xyz * vec3(u_xlat34);
        u_xlat35 = dot(u_xlat3.xyz, unity_SpotDirection[7].xyz);
        u_xlat35 = max(u_xlat35, 0.0);
        u_xlat16_9.x = u_xlat35 + (-unity_LightAtten[7].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[7].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat3.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[7].xyz;
        u_xlatb35 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat11.xyz * vec3(u_xlat34) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_40 = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_40 = exp2(u_xlat16_40);
        u_xlat16_40 = min(u_xlat16_40, 1.0);
        u_xlat16_40 = u_xlat16_40 * u_xlat16_8;
        u_xlat16_10.xyz = vec3(u_xlat16_40) * unity_LightColor[7].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb35)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
    }
    vs_COLOR1.xyz = u_xlat16_19.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_COLOR0.xyz = u_xlat16_7.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat1.wwww + u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    SV_Target0.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SPOT" "STEREO_MULTIVIEW_ON" }
"// 5946 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD1;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
int u_xlati2;
vec3 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
bool u_xlatb14;
float u_xlat36;
float u_xlat37;
mediump float u_xlat16_43;
mediump float u_xlat16_44;
void main()
{
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat0.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat1.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat2.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat3.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].www + u_xlat4.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].www + u_xlat5.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].yyy;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].xxx + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].zzz + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].www + u_xlat6.xyz;
    u_xlat1.xyz = u_xlat1.xyz * in_POSITION0.yyy;
    u_xlat0.xyz = u_xlat0.xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat2.xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat3.xyz + u_xlat0.xyz;
    u_xlat1.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat1.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat1.z = dot(u_xlat6.xyz, in_NORMAL0.xyz);
    u_xlat36 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat36 = inversesqrt(u_xlat36);
    u_xlat1.xyz = vec3(u_xlat36) * u_xlat1.xyz;
    u_xlat36 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat37 = inversesqrt(u_xlat36);
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_43 = _Shininess * 128.0;
    u_xlat16_8.xyz = u_xlat16_7.xyz;
    u_xlat16_9.x = float(0.0);
    u_xlat16_9.y = float(0.0);
    u_xlat16_9.z = float(0.0);
    for(int u_xlati_loop_1 = 0 ; u_xlati_loop_1<unity_VertexLightParams.x ; u_xlati_loop_1++)
    {
        u_xlat16_44 = dot(u_xlat1.xyz, unity_LightPosition[u_xlati_loop_1].xyz);
        u_xlat16_44 = max(u_xlat16_44, 0.0);
        u_xlat16_10.xyz = vec3(u_xlat16_44) * _Color.xyz;
        u_xlat16_10.xyz = u_xlat16_10.xyz * unity_LightColor[u_xlati_loop_1].xyz;
        u_xlatb14 = 0.0<u_xlat16_44;
        if(u_xlatb14){
            u_xlat16_11.xyz = (-u_xlat0.xyz) * vec3(u_xlat37) + unity_LightPosition[u_xlati_loop_1].xyz;
            u_xlat16_44 = dot(u_xlat16_11.xyz, u_xlat16_11.xyz);
            u_xlat16_44 = inversesqrt(u_xlat16_44);
            u_xlat16_11.xyz = vec3(u_xlat16_44) * u_xlat16_11.xyz;
            u_xlat16_44 = dot(u_xlat1.xyz, u_xlat16_11.xyz);
            u_xlat16_44 = max(u_xlat16_44, 0.0);
            u_xlat16_44 = log2(u_xlat16_44);
            u_xlat16_44 = u_xlat16_43 * u_xlat16_44;
            u_xlat16_44 = exp2(u_xlat16_44);
            u_xlat16_44 = min(u_xlat16_44, 1.0);
            u_xlat16_44 = u_xlat16_44 * 0.5;
            u_xlat16_9.xyz = vec3(u_xlat16_44) * unity_LightColor[u_xlati_loop_1].xyz + u_xlat16_9.xyz;
        }
        u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.5, 0.5, 0.5);
        u_xlat16_10.xyz = min(u_xlat16_10.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_8.xyz = u_xlat16_8.xyz + u_xlat16_10.xyz;
    }
    vs_COLOR1.xyz = u_xlat16_9.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_COLOR0.xyz = u_xlat16_8.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0.x = sqrt(u_xlat36);
    u_xlat0.x = u_xlat0.x * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD1 = exp2(u_xlat0.x);
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz + (-unity_FogColor.xyz);
    SV_Target0.xyz = vec3(vs_TEXCOORD1) * u_xlat16_1.xyz + unity_FogColor.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"// 5126 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
mediump vec3 u_xlat16_11;
vec3 u_xlat12;
int u_xlati14;
bool u_xlatb26;
float u_xlat37;
mediump float u_xlat16_43;
mediump float u_xlat16_44;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat12.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat12.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat12.xyz;
    u_xlat12.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat12.xyz;
    u_xlat12.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat12.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat1.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat2.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat3.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].www + u_xlat4.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].www + u_xlat5.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].yyy;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].xxx + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].zzz + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].www + u_xlat6.xyz;
    u_xlat1.xyz = u_xlat1.xyz * in_POSITION0.yyy;
    u_xlat12.xyz = u_xlat12.xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat12.xyz = u_xlat2.xyz * in_POSITION0.zzz + u_xlat12.xyz;
    u_xlat12.xyz = u_xlat3.xyz + u_xlat12.xyz;
    u_xlat1.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat1.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat1.z = dot(u_xlat6.xyz, in_NORMAL0.xyz);
    u_xlat37 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat37 = inversesqrt(u_xlat37);
    u_xlat1.xyz = vec3(u_xlat37) * u_xlat1.xyz;
    u_xlat37 = dot(u_xlat12.xyz, u_xlat12.xyz);
    u_xlat2.x = inversesqrt(u_xlat37);
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_43 = _Shininess * 128.0;
    u_xlat16_8.xyz = u_xlat16_7.xyz;
    u_xlat16_9.x = float(0.0);
    u_xlat16_9.y = float(0.0);
    u_xlat16_9.z = float(0.0);
    for(int u_xlati_loop_1 = 0 ; u_xlati_loop_1<unity_VertexLightParams.x ; u_xlati_loop_1++)
    {
        u_xlat16_44 = dot(u_xlat1.xyz, unity_LightPosition[u_xlati_loop_1].xyz);
        u_xlat16_44 = max(u_xlat16_44, 0.0);
        u_xlat16_10.xyz = vec3(u_xlat16_44) * _Color.xyz;
        u_xlat16_10.xyz = u_xlat16_10.xyz * unity_LightColor[u_xlati_loop_1].xyz;
        u_xlatb26 = 0.0<u_xlat16_44;
        if(u_xlatb26){
            u_xlat16_11.xyz = (-u_xlat12.xyz) * u_xlat2.xxx + unity_LightPosition[u_xlati_loop_1].xyz;
            u_xlat16_44 = dot(u_xlat16_11.xyz, u_xlat16_11.xyz);
            u_xlat16_44 = inversesqrt(u_xlat16_44);
            u_xlat16_11.xyz = vec3(u_xlat16_44) * u_xlat16_11.xyz;
            u_xlat16_44 = dot(u_xlat1.xyz, u_xlat16_11.xyz);
            u_xlat16_44 = max(u_xlat16_44, 0.0);
            u_xlat16_44 = log2(u_xlat16_44);
            u_xlat16_44 = u_xlat16_43 * u_xlat16_44;
            u_xlat16_44 = exp2(u_xlat16_44);
            u_xlat16_44 = min(u_xlat16_44, 1.0);
            u_xlat16_44 = u_xlat16_44 * 0.5;
            u_xlat16_9.xyz = vec3(u_xlat16_44) * unity_LightColor[u_xlati_loop_1].xyz + u_xlat16_9.xyz;
        }
        u_xlat16_10.xyz = u_xlat16_10.xyz * vec3(0.5, 0.5, 0.5);
        u_xlat16_10.xyz = min(u_xlat16_10.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_8.xyz = u_xlat16_8.xyz + u_xlat16_10.xyz;
    }
    vs_COLOR1.xyz = u_xlat16_9.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_COLOR0.xyz = u_xlat16_8.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat12.x = sqrt(u_xlat37);
    u_xlat12.x = u_xlat12.x * unity_FogParams.x;
    u_xlat12.x = u_xlat12.x * (-u_xlat12.x);
    vs_TEXCOORD1 = exp2(u_xlat12.x);
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat1.wwww + u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz + (-unity_FogColor.xyz);
    SV_Target0.xyz = vec3(vs_TEXCOORD1) * u_xlat16_1.xyz + unity_FogColor.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 5636 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "POINT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	mediump vec4 unity_LightAtten[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD1;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec3 u_xlat2;
bool u_xlatb2;
mediump vec4 u_xlat16_3;
vec3 u_xlat4;
vec3 u_xlat5;
bool u_xlatb5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
vec3 u_xlat9;
bool u_xlatb9;
float u_xlat10;
vec3 u_xlat11;
vec3 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump vec3 u_xlat16_14;
vec3 u_xlat15;
vec3 u_xlat16;
bool u_xlatb16;
float u_xlat17;
mediump vec3 u_xlat16_18;
vec3 u_xlat19;
vec3 u_xlat21;
mediump vec3 u_xlat16_22;
int u_xlati24;
bool u_xlatb24;
mediump vec3 u_xlat16_25;
mediump vec3 u_xlat16_26;
vec3 u_xlat28;
vec3 u_xlat29;
bool u_xlatb29;
vec3 u_xlat31;
vec3 u_xlat32;
bool u_xlatb32;
vec3 u_xlat35;
vec3 u_xlat36;
bool u_xlatb36;
mediump float u_xlat16_41;
bool u_xlatb43;
mediump float u_xlat16_44;
mediump float u_xlat16_45;
float u_xlat48;
bool u_xlatb48;
float u_xlat51;
bool u_xlatb51;
float u_xlat55;
bool u_xlatb55;
float u_xlat58;
float u_xlat61;
float u_xlat62;
mediump float u_xlat16_63;
mediump float u_xlat16_64;
bool u_xlatb65;
float u_xlat67;
bool u_xlatb68;
float u_xlat70;
bool u_xlatb72;
float u_xlat74;
void main()
{
    u_xlatb0 = unity_LightPosition[1].w!=0.0;
    u_xlat19.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat19.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat19.xyz;
    u_xlat19.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat19.xyz;
    u_xlat19.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat19.xyz;
    u_xlat19.xyz = u_xlat19.xyz * in_POSITION0.yyy;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat1.xyz;
    u_xlat19.xyz = u_xlat1.xyz * in_POSITION0.xxx + u_xlat19.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat1.xyz;
    u_xlat19.xyz = u_xlat1.xyz * in_POSITION0.zzz + u_xlat19.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat1.xyz;
    u_xlat19.xyz = u_xlat19.xyz + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat19.xyz) * unity_LightPosition[1].www + unity_LightPosition[1].xyz;
    u_xlat58 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlatb2 = unity_LightAtten[1].w<u_xlat58;
    u_xlatb0 = u_xlatb0 && u_xlatb2;
    u_xlat2.x = unity_LightAtten[1].z * u_xlat58 + 1.0;
    u_xlat58 = max(u_xlat58, 9.99999997e-07);
    u_xlat58 = inversesqrt(u_xlat58);
    u_xlat2.x = float(1.0) / u_xlat2.x;
    u_xlat2.x = u_xlat2.x * 0.5;
    u_xlat16_3.x = (u_xlatb0) ? 0.0 : u_xlat2.x;
    u_xlat2.xyz = vec3(u_xlat58) * u_xlat1.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].www + u_xlat4.xyz;
    u_xlat4.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].www + u_xlat5.xyz;
    u_xlat4.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].www + u_xlat5.xyz;
    u_xlat4.z = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat0.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat4.xyz = u_xlat0.xxx * u_xlat4.xyz;
    u_xlat16_22.x = dot(u_xlat4.xyz, u_xlat2.xyz);
    u_xlat16_22.x = max(u_xlat16_22.x, 0.0);
    u_xlat16_6.xyz = u_xlat16_22.xxx * _Color.xyz;
    u_xlatb0 = 0.0<u_xlat16_22.x;
    u_xlat16_22.xyz = u_xlat16_6.xyz * unity_LightColor[1].xyz;
    u_xlat16_22.xyz = u_xlat16_3.xxx * u_xlat16_22.xyz;
    u_xlat16_22.xyz = min(u_xlat16_22.xyz, vec3(1.0, 1.0, 1.0));
    u_xlatb2 = unity_LightPosition[0].w!=0.0;
    u_xlat21.xyz = (-u_xlat19.xyz) * unity_LightPosition[0].www + unity_LightPosition[0].xyz;
    u_xlat61 = dot(u_xlat21.xyz, u_xlat21.xyz);
    u_xlatb5 = unity_LightAtten[0].w<u_xlat61;
    u_xlatb2 = u_xlatb2 && u_xlatb5;
    u_xlat5.x = unity_LightAtten[0].z * u_xlat61 + 1.0;
    u_xlat61 = max(u_xlat61, 9.99999997e-07);
    u_xlat61 = inversesqrt(u_xlat61);
    u_xlat5.x = float(1.0) / u_xlat5.x;
    u_xlat5.x = u_xlat5.x * 0.5;
    u_xlat16_6.x = (u_xlatb2) ? 0.0 : u_xlat5.x;
    u_xlat5.xyz = u_xlat21.xyz * vec3(u_xlat61);
    u_xlat16_25.x = dot(u_xlat4.xyz, u_xlat5.xyz);
    u_xlat16_25.x = max(u_xlat16_25.x, 0.0);
    u_xlat16_7.xyz = u_xlat16_25.xxx * _Color.xyz;
    u_xlatb2 = 0.0<u_xlat16_25.x;
    u_xlat16_25.xyz = u_xlat16_7.xyz * unity_LightColor[0].xyz;
    u_xlat16_25.xyz = u_xlat16_6.xxx * u_xlat16_25.xyz;
    u_xlat16_25.xyz = min(u_xlat16_25.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_25.xyz = u_xlat16_25.xyz + u_xlat16_7.xyz;
    u_xlatb5 = 0<unity_VertexLightParams.x;
    u_xlat16_25.xyz = (bool(u_xlatb5)) ? u_xlat16_25.xyz : u_xlat16_7.xyz;
    u_xlat16_22.xyz = u_xlat16_22.xyz + u_xlat16_25.xyz;
    u_xlati24 = u_xlatb5 ? 1 : int(0);
    u_xlatb43 = u_xlati24<unity_VertexLightParams.x;
    u_xlati24 = (u_xlatb43) ? 2 : u_xlati24;
    u_xlat16_22.xyz = (bool(u_xlatb43)) ? u_xlat16_22.xyz : u_xlat16_25.xyz;
    u_xlat8.xyz = (-u_xlat19.xyz) * unity_LightPosition[2].www + unity_LightPosition[2].xyz;
    u_xlat62 = dot(u_xlat8.xyz, u_xlat8.xyz);
    u_xlatb65 = unity_LightAtten[2].w<u_xlat62;
    u_xlatb9 = unity_LightPosition[2].w!=0.0;
    u_xlatb65 = u_xlatb65 && u_xlatb9;
    u_xlat9.x = unity_LightAtten[2].z * u_xlat62 + 1.0;
    u_xlat62 = max(u_xlat62, 9.99999997e-07);
    u_xlat62 = inversesqrt(u_xlat62);
    u_xlat9.x = float(1.0) / u_xlat9.x;
    u_xlat9.x = u_xlat9.x * 0.5;
    u_xlat16_25.x = (u_xlatb65) ? 0.0 : u_xlat9.x;
    u_xlat9.xyz = vec3(u_xlat62) * u_xlat8.xyz;
    u_xlat16_44 = dot(u_xlat4.xyz, u_xlat9.xyz);
    u_xlat16_44 = max(u_xlat16_44, 0.0);
    u_xlat16_7.xyz = vec3(u_xlat16_44) * _Color.xyz;
    u_xlatb65 = 0.0<u_xlat16_44;
    u_xlat16_7.xyz = u_xlat16_7.xyz * unity_LightColor[2].xyz;
    u_xlat16_7.xyz = u_xlat16_25.xxx * u_xlat16_7.xyz;
    u_xlat16_7.xyz = min(u_xlat16_7.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_7.xyz = u_xlat16_22.xyz + u_xlat16_7.xyz;
    u_xlatb9 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb9 = u_xlatb43 && u_xlatb9;
    u_xlat16_22.xyz = (bool(u_xlatb9)) ? u_xlat16_7.xyz : u_xlat16_22.xyz;
    u_xlat28.xyz = (-u_xlat19.xyz) * unity_LightPosition[3].www + unity_LightPosition[3].xyz;
    u_xlat10 = dot(u_xlat28.xyz, u_xlat28.xyz);
    u_xlatb29 = unity_LightAtten[3].w<u_xlat10;
    u_xlatb48 = unity_LightPosition[3].w!=0.0;
    u_xlatb29 = u_xlatb29 && u_xlatb48;
    u_xlat48 = unity_LightAtten[3].z * u_xlat10 + 1.0;
    u_xlat10 = max(u_xlat10, 9.99999997e-07);
    u_xlat10 = inversesqrt(u_xlat10);
    u_xlat48 = float(1.0) / u_xlat48;
    u_xlat48 = u_xlat48 * 0.5;
    u_xlat16_44 = (u_xlatb29) ? 0.0 : u_xlat48;
    u_xlat29.xyz = u_xlat28.xyz * vec3(u_xlat10);
    u_xlat16_63 = dot(u_xlat4.xyz, u_xlat29.xyz);
    u_xlat16_63 = max(u_xlat16_63, 0.0);
    u_xlat16_7.xyz = vec3(u_xlat16_63) * _Color.xyz;
    u_xlatb29 = 0.0<u_xlat16_63;
    u_xlat16_7.xyz = u_xlat16_7.xyz * unity_LightColor[3].xyz;
    u_xlat16_7.xyz = vec3(u_xlat16_44) * u_xlat16_7.xyz;
    u_xlat16_7.xyz = min(u_xlat16_7.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_7.xyz = u_xlat16_22.xyz + u_xlat16_7.xyz;
    u_xlati24 = (u_xlatb9) ? 3 : u_xlati24;
    u_xlatb48 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb48 = u_xlatb9 && u_xlatb48;
    u_xlat16_22.xyz = (bool(u_xlatb48)) ? u_xlat16_7.xyz : u_xlat16_22.xyz;
    u_xlat11.xyz = (-u_xlat19.xyz) * unity_LightPosition[4].www + unity_LightPosition[4].xyz;
    u_xlat67 = dot(u_xlat11.xyz, u_xlat11.xyz);
    u_xlatb68 = unity_LightAtten[4].w<u_xlat67;
    u_xlatb12 = unity_LightPosition[4].w!=0.0;
    u_xlatb68 = u_xlatb68 && u_xlatb12;
    u_xlat12.x = unity_LightAtten[4].z * u_xlat67 + 1.0;
    u_xlat67 = max(u_xlat67, 9.99999997e-07);
    u_xlat67 = inversesqrt(u_xlat67);
    u_xlat12.x = float(1.0) / u_xlat12.x;
    u_xlat12.x = u_xlat12.x * 0.5;
    u_xlat16_63 = (u_xlatb68) ? 0.0 : u_xlat12.x;
    u_xlat12.xyz = vec3(u_xlat67) * u_xlat11.xyz;
    u_xlat16_7.x = dot(u_xlat4.xyz, u_xlat12.xyz);
    u_xlat16_7.x = max(u_xlat16_7.x, 0.0);
    u_xlat16_26.xyz = u_xlat16_7.xxx * _Color.xyz;
    u_xlatb68 = 0.0<u_xlat16_7.x;
    u_xlat16_7.xyz = u_xlat16_26.xyz * unity_LightColor[4].xyz;
    u_xlat16_7.xyz = vec3(u_xlat16_63) * u_xlat16_7.xyz;
    u_xlat16_7.xyz = min(u_xlat16_7.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_7.xyz = u_xlat16_22.xyz + u_xlat16_7.xyz;
    u_xlati24 = (u_xlatb48) ? 4 : u_xlati24;
    u_xlatb12 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb12 = u_xlatb48 && u_xlatb12;
    u_xlat16_22.xyz = (bool(u_xlatb12)) ? u_xlat16_7.xyz : u_xlat16_22.xyz;
    u_xlat31.xyz = (-u_xlat19.xyz) * unity_LightPosition[5].www + unity_LightPosition[5].xyz;
    u_xlat13 = dot(u_xlat31.xyz, u_xlat31.xyz);
    u_xlatb32 = unity_LightAtten[5].w<u_xlat13;
    u_xlatb51 = unity_LightPosition[5].w!=0.0;
    u_xlatb32 = u_xlatb32 && u_xlatb51;
    u_xlat51 = unity_LightAtten[5].z * u_xlat13 + 1.0;
    u_xlat13 = max(u_xlat13, 9.99999997e-07);
    u_xlat13 = inversesqrt(u_xlat13);
    u_xlat51 = float(1.0) / u_xlat51;
    u_xlat51 = u_xlat51 * 0.5;
    u_xlat16_7.x = (u_xlatb32) ? 0.0 : u_xlat51;
    u_xlat32.xyz = u_xlat31.xyz * vec3(u_xlat13);
    u_xlat16_26.x = dot(u_xlat4.xyz, u_xlat32.xyz);
    u_xlat16_26.x = max(u_xlat16_26.x, 0.0);
    u_xlat16_14.xyz = u_xlat16_26.xxx * _Color.xyz;
    u_xlatb32 = 0.0<u_xlat16_26.x;
    u_xlat16_26.xyz = u_xlat16_14.xyz * unity_LightColor[5].xyz;
    u_xlat16_26.xyz = u_xlat16_7.xxx * u_xlat16_26.xyz;
    u_xlat16_26.xyz = min(u_xlat16_26.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_26.xyz = u_xlat16_22.xyz + u_xlat16_26.xyz;
    u_xlati24 = (u_xlatb12) ? 5 : u_xlati24;
    u_xlatb51 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb51 = u_xlatb12 && u_xlatb51;
    u_xlat16_22.xyz = (bool(u_xlatb51)) ? u_xlat16_26.xyz : u_xlat16_22.xyz;
    u_xlat15.xyz = (-u_xlat19.xyz) * unity_LightPosition[6].www + unity_LightPosition[6].xyz;
    u_xlat70 = dot(u_xlat15.xyz, u_xlat15.xyz);
    u_xlatb72 = unity_LightAtten[6].w<u_xlat70;
    u_xlatb16 = unity_LightPosition[6].w!=0.0;
    u_xlatb72 = u_xlatb72 && u_xlatb16;
    u_xlat16.x = unity_LightAtten[6].z * u_xlat70 + 1.0;
    u_xlat70 = max(u_xlat70, 9.99999997e-07);
    u_xlat70 = inversesqrt(u_xlat70);
    u_xlat16.x = float(1.0) / u_xlat16.x;
    u_xlat16.x = u_xlat16.x * 0.5;
    u_xlat16_26.x = (u_xlatb72) ? 0.0 : u_xlat16.x;
    u_xlat16.xyz = vec3(u_xlat70) * u_xlat15.xyz;
    u_xlat16_45 = dot(u_xlat4.xyz, u_xlat16.xyz);
    u_xlat16_45 = max(u_xlat16_45, 0.0);
    u_xlat16_14.xyz = vec3(u_xlat16_45) * _Color.xyz;
    u_xlatb72 = 0.0<u_xlat16_45;
    u_xlat16_14.xyz = u_xlat16_14.xyz * unity_LightColor[6].xyz;
    u_xlat16_14.xyz = u_xlat16_26.xxx * u_xlat16_14.xyz;
    u_xlat16_14.xyz = min(u_xlat16_14.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_14.xyz = u_xlat16_22.xyz + u_xlat16_14.xyz;
    u_xlati24 = (u_xlatb51) ? 6 : u_xlati24;
    u_xlatb16 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb16 = u_xlatb51 && u_xlatb16;
    u_xlat16_22.xyz = (bool(u_xlatb16)) ? u_xlat16_14.xyz : u_xlat16_22.xyz;
    u_xlat35.xyz = (-u_xlat19.xyz) * unity_LightPosition[7].www + unity_LightPosition[7].xyz;
    u_xlat17 = dot(u_xlat35.xyz, u_xlat35.xyz);
    u_xlatb36 = unity_LightAtten[7].w<u_xlat17;
    u_xlatb55 = unity_LightPosition[7].w!=0.0;
    u_xlatb36 = u_xlatb36 && u_xlatb55;
    u_xlat55 = unity_LightAtten[7].z * u_xlat17 + 1.0;
    u_xlat17 = max(u_xlat17, 9.99999997e-07);
    u_xlat17 = inversesqrt(u_xlat17);
    u_xlat55 = float(1.0) / u_xlat55;
    u_xlat55 = u_xlat55 * 0.5;
    u_xlat16_45 = (u_xlatb36) ? 0.0 : u_xlat55;
    u_xlat36.xyz = u_xlat35.xyz * vec3(u_xlat17);
    u_xlat16_64 = dot(u_xlat4.xyz, u_xlat36.xyz);
    u_xlat16_64 = max(u_xlat16_64, 0.0);
    u_xlat16_14.xyz = vec3(u_xlat16_64) * _Color.xyz;
    u_xlatb36 = 0.0<u_xlat16_64;
    u_xlat16_14.xyz = u_xlat16_14.xyz * unity_LightColor[7].xyz;
    u_xlat16_14.xyz = vec3(u_xlat16_45) * u_xlat16_14.xyz;
    u_xlat16_14.xyz = min(u_xlat16_14.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_14.xyz = u_xlat16_22.xyz + u_xlat16_14.xyz;
    u_xlati24 = (u_xlatb16) ? 7 : u_xlati24;
    u_xlatb24 = u_xlati24<unity_VertexLightParams.x;
    u_xlatb24 = u_xlatb24 && u_xlatb16;
    vs_COLOR0.xyz = (bool(u_xlatb24)) ? u_xlat16_14.xyz : u_xlat16_22.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    u_xlat55 = dot(u_xlat19.xyz, u_xlat19.xyz);
    u_xlat74 = inversesqrt(u_xlat55);
    u_xlat55 = sqrt(u_xlat55);
    u_xlat55 = u_xlat55 * unity_FogParams.x;
    u_xlat55 = u_xlat55 * (-u_xlat55);
    vs_TEXCOORD1 = exp2(u_xlat55);
    u_xlat19.xyz = u_xlat19.xyz * vec3(u_xlat74);
    u_xlat16_22.xyz = u_xlat21.xyz * vec3(u_xlat61) + (-u_xlat19.xyz);
    u_xlat16_64 = dot(u_xlat16_22.xyz, u_xlat16_22.xyz);
    u_xlat16_64 = inversesqrt(u_xlat16_64);
    u_xlat16_22.xyz = u_xlat16_22.xyz * vec3(u_xlat16_64);
    u_xlat16_22.x = dot(u_xlat4.xyz, u_xlat16_22.xyz);
    u_xlat16_22.x = max(u_xlat16_22.x, 0.0);
    u_xlat16_22.x = log2(u_xlat16_22.x);
    u_xlat16_41 = _Shininess * 128.0;
    u_xlat16_22.x = u_xlat16_22.x * u_xlat16_41;
    u_xlat16_22.x = exp2(u_xlat16_22.x);
    u_xlat16_22.x = min(u_xlat16_22.x, 1.0);
    u_xlat16_22.x = u_xlat16_22.x * u_xlat16_6.x;
    u_xlat16_14.xyz = u_xlat16_22.xxx * unity_LightColor[0].xyz;
    u_xlat16_14.xyz = (bool(u_xlatb2)) ? u_xlat16_14.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_14.xyz = (bool(u_xlatb5)) ? u_xlat16_14.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_18.xyz = u_xlat1.xyz * vec3(u_xlat58) + (-u_xlat19.xyz);
    u_xlat16_22.x = dot(u_xlat16_18.xyz, u_xlat16_18.xyz);
    u_xlat16_22.x = inversesqrt(u_xlat16_22.x);
    u_xlat16_18.xyz = u_xlat16_22.xxx * u_xlat16_18.xyz;
    u_xlat16_22.x = dot(u_xlat4.xyz, u_xlat16_18.xyz);
    u_xlat16_22.x = max(u_xlat16_22.x, 0.0);
    u_xlat16_22.x = log2(u_xlat16_22.x);
    u_xlat16_22.x = u_xlat16_22.x * u_xlat16_41;
    u_xlat16_22.x = exp2(u_xlat16_22.x);
    u_xlat16_22.x = min(u_xlat16_22.x, 1.0);
    u_xlat16_3.x = u_xlat16_22.x * u_xlat16_3.x;
    u_xlat16_3.xyw = u_xlat16_3.xxx * unity_LightColor[1].xyz + u_xlat16_14.xyz;
    u_xlat16_3.xyw = (bool(u_xlatb0)) ? u_xlat16_3.xyw : u_xlat16_14.xyz;
    u_xlat16_3.xyw = (bool(u_xlatb43)) ? u_xlat16_3.xyw : u_xlat16_14.xyz;
    u_xlat16_14.xyz = u_xlat8.xyz * vec3(u_xlat62) + (-u_xlat19.xyz);
    u_xlat16_6.x = dot(u_xlat16_14.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_14.xyz = u_xlat16_6.xxx * u_xlat16_14.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_25.x;
    u_xlat16_14.xyz = u_xlat16_6.xxx * unity_LightColor[2].xyz + u_xlat16_3.xyw;
    u_xlat16_14.xyz = (bool(u_xlatb65)) ? u_xlat16_14.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb9)) ? u_xlat16_14.xyz : u_xlat16_3.xyw;
    u_xlat16_14.xyz = u_xlat28.xyz * vec3(u_xlat10) + (-u_xlat19.xyz);
    u_xlat16_6.x = dot(u_xlat16_14.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_14.xyz = u_xlat16_6.xxx * u_xlat16_14.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_44;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[3].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb29)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb48)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_6.xyz = u_xlat11.xyz * vec3(u_xlat67) + (-u_xlat19.xyz);
    u_xlat16_64 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_64 = inversesqrt(u_xlat16_64);
    u_xlat16_6.xyz = u_xlat16_6.xyz * vec3(u_xlat16_64);
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_63;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[4].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb68)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb12)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_6.xyz = u_xlat31.xyz * vec3(u_xlat13) + (-u_xlat19.xyz);
    u_xlat16_63 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_63 = inversesqrt(u_xlat16_63);
    u_xlat16_6.xyz = vec3(u_xlat16_63) * u_xlat16_6.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_7.x;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[5].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb32)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb51)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_6.xyz = u_xlat15.xyz * vec3(u_xlat70) + (-u_xlat19.xyz);
    u_xlat16_14.xyz = u_xlat35.xyz * vec3(u_xlat17) + (-u_xlat19.xyz);
    u_xlat16_63 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_63 = inversesqrt(u_xlat16_63);
    u_xlat16_6.xyz = vec3(u_xlat16_63) * u_xlat16_6.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_26.x;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[6].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb72)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyw = (bool(u_xlatb16)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_6.x = dot(u_xlat16_14.xyz, u_xlat16_14.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_6.xyz = u_xlat16_6.xxx * u_xlat16_14.xyz;
    u_xlat16_6.x = dot(u_xlat4.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_41 = u_xlat16_41 * u_xlat16_6.x;
    u_xlat16_41 = exp2(u_xlat16_41);
    u_xlat16_41 = min(u_xlat16_41, 1.0);
    u_xlat16_41 = u_xlat16_41 * u_xlat16_45;
    u_xlat16_6.xyz = vec3(u_xlat16_41) * unity_LightColor[7].xyz + u_xlat16_3.xyw;
    u_xlat16_6.xyz = (bool(u_xlatb36)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    u_xlat16_3.xyz = (bool(u_xlatb24)) ? u_xlat16_6.xyz : u_xlat16_3.xyw;
    vs_COLOR1.xyz = u_xlat16_3.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz + (-unity_FogColor.xyz);
    SV_Target0.xyz = vec3(vs_TEXCOORD1) * u_xlat16_1.xyz + unity_FogColor.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "POINT" }
"// 5602 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "POINT" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	mediump vec4 unity_LightAtten[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
bool u_xlatb7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec3 u_xlat10;
vec3 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec3 u_xlat13;
vec3 u_xlat14;
mediump vec3 u_xlat16_15;
vec3 u_xlat16;
bool u_xlatb16;
vec3 u_xlat17;
vec3 u_xlat18;
mediump vec3 u_xlat16_19;
vec3 u_xlat20;
vec3 u_xlat22;
bool u_xlatb22;
mediump vec3 u_xlat16_25;
mediump vec3 u_xlat16_26;
vec3 u_xlat27;
mediump vec3 u_xlat16_28;
vec3 u_xlat29;
bool u_xlatb29;
vec3 u_xlat31;
vec3 u_xlat32;
bool u_xlatb32;
float u_xlat36;
bool u_xlatb36;
float u_xlat42;
bool u_xlatb42;
mediump float u_xlat16_46;
mediump float u_xlat16_48;
bool u_xlatb49;
float u_xlat52;
float u_xlat56;
float u_xlat61;
bool u_xlatb61;
float u_xlat62;
bool u_xlatb62;
float u_xlat63;
int u_xlati63;
bool u_xlatb63;
bool u_xlatb64;
mediump float u_xlat16_65;
mediump float u_xlat16_66;
mediump float u_xlat16_68;
float u_xlat69;
float u_xlat70;
bool u_xlatb70;
bool u_xlatb72;
float u_xlat73;
bool u_xlatb73;
float u_xlat74;
bool u_xlatb76;
float u_xlat77;
bool u_xlatb77;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat20.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat20.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat20.xyz;
    u_xlat20.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat20.xyz;
    u_xlat20.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat20.xyz;
    u_xlat20.xyz = u_xlat20.xyz * in_POSITION0.yyy;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat1.xyz;
    u_xlat20.xyz = u_xlat1.xyz * in_POSITION0.xxx + u_xlat20.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat1.xyz;
    u_xlat20.xyz = u_xlat1.xyz * in_POSITION0.zzz + u_xlat20.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat1.xyz;
    u_xlat20.xyz = u_xlat20.xyz + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat20.xyz) * unity_LightPosition[1].www + unity_LightPosition[1].xyz;
    u_xlat61 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat2.x = max(u_xlat61, 9.99999997e-07);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat22.xyz = u_xlat1.xyz * u_xlat2.xxx;
    u_xlat3.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].yyy;
    u_xlat3.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].www + u_xlat3.xyz;
    u_xlat3.x = dot(u_xlat3.xyz, in_NORMAL0.xyz);
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].www + u_xlat4.xyz;
    u_xlat3.y = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].www + u_xlat4.xyz;
    u_xlat3.z = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat63 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat63 = inversesqrt(u_xlat63);
    u_xlat3.xyz = vec3(u_xlat63) * u_xlat3.xyz;
    u_xlat16_5.x = dot(u_xlat3.xyz, u_xlat22.xyz);
    u_xlat16_5.x = max(u_xlat16_5.x, 0.0);
    u_xlat16_25.xyz = u_xlat16_5.xxx * _Color.xyz;
    u_xlatb22 = 0.0<u_xlat16_5.x;
    u_xlat16_5.xyz = u_xlat16_25.xyz * unity_LightColor[1].xyz;
    u_xlatb42 = unity_LightPosition[1].w!=0.0;
    u_xlatb62 = unity_LightAtten[1].w<u_xlat61;
    u_xlat61 = unity_LightAtten[1].z * u_xlat61 + 1.0;
    u_xlat61 = float(1.0) / u_xlat61;
    u_xlat61 = u_xlat61 * 0.5;
    u_xlatb42 = u_xlatb62 && u_xlatb42;
    u_xlat16_65 = (u_xlatb42) ? 0.0 : u_xlat61;
    u_xlat16_5.xyz = vec3(u_xlat16_65) * u_xlat16_5.xyz;
    u_xlat16_5.xyz = min(u_xlat16_5.xyz, vec3(1.0, 1.0, 1.0));
    u_xlatb61 = unity_LightPosition[0].w!=0.0;
    u_xlat4.xyz = (-u_xlat20.xyz) * unity_LightPosition[0].www + unity_LightPosition[0].xyz;
    u_xlat42 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlatb62 = unity_LightAtten[0].w<u_xlat42;
    u_xlatb61 = u_xlatb61 && u_xlatb62;
    u_xlat62 = unity_LightAtten[0].z * u_xlat42 + 1.0;
    u_xlat42 = max(u_xlat42, 9.99999997e-07);
    u_xlat42 = inversesqrt(u_xlat42);
    u_xlat62 = float(1.0) / u_xlat62;
    u_xlat62 = u_xlat62 * 0.5;
    u_xlat16_6.x = (u_xlatb61) ? 0.0 : u_xlat62;
    u_xlat7.xyz = vec3(u_xlat42) * u_xlat4.xyz;
    u_xlat16_26.x = dot(u_xlat3.xyz, u_xlat7.xyz);
    u_xlat16_26.x = max(u_xlat16_26.x, 0.0);
    u_xlat16_8.xyz = u_xlat16_26.xxx * _Color.xyz;
    u_xlatb61 = 0.0<u_xlat16_26.x;
    u_xlat16_26.xyz = u_xlat16_8.xyz * unity_LightColor[0].xyz;
    u_xlat16_26.xyz = u_xlat16_6.xxx * u_xlat16_26.xyz;
    u_xlat16_26.xyz = min(u_xlat16_26.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_8.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_26.xyz = u_xlat16_26.xyz + u_xlat16_8.xyz;
    u_xlatb62 = 0<unity_VertexLightParams.x;
    u_xlat16_26.xyz = (bool(u_xlatb62)) ? u_xlat16_26.xyz : u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_26.xyz;
    u_xlati63 = u_xlatb62 ? 1 : int(0);
    u_xlatb64 = u_xlati63<unity_VertexLightParams.x;
    u_xlati63 = (u_xlatb64) ? 2 : u_xlati63;
    u_xlat16_5.xyz = (bool(u_xlatb64)) ? u_xlat16_5.xyz : u_xlat16_26.xyz;
    u_xlatb7 = unity_LightPosition[2].w!=0.0;
    u_xlat27.xyz = (-u_xlat20.xyz) * unity_LightPosition[2].www + unity_LightPosition[2].xyz;
    u_xlat9 = dot(u_xlat27.xyz, u_xlat27.xyz);
    u_xlatb29 = unity_LightAtten[2].w<u_xlat9;
    u_xlatb7 = u_xlatb7 && u_xlatb29;
    u_xlat29.x = unity_LightAtten[2].z * u_xlat9 + 1.0;
    u_xlat9 = max(u_xlat9, 9.99999997e-07);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat29.x = float(1.0) / u_xlat29.x;
    u_xlat29.x = u_xlat29.x * 0.5;
    u_xlat16_26.x = (u_xlatb7) ? 0.0 : u_xlat29.x;
    u_xlat29.xyz = u_xlat27.xyz * vec3(u_xlat9);
    u_xlat16_46 = dot(u_xlat3.xyz, u_xlat29.xyz);
    u_xlat16_46 = max(u_xlat16_46, 0.0);
    u_xlat16_8.xyz = vec3(u_xlat16_46) * _Color.xyz;
    u_xlatb7 = 0.0<u_xlat16_46;
    u_xlat16_8.xyz = u_xlat16_8.xyz * unity_LightColor[2].xyz;
    u_xlat16_8.xyz = u_xlat16_26.xxx * u_xlat16_8.xyz;
    u_xlat16_8.xyz = min(u_xlat16_8.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_8.xyz = u_xlat16_5.xyz + u_xlat16_8.xyz;
    u_xlatb29 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb29 = u_xlatb64 && u_xlatb29;
    u_xlat16_5.xyz = (bool(u_xlatb29)) ? u_xlat16_8.xyz : u_xlat16_5.xyz;
    u_xlatb49 = unity_LightPosition[3].w!=0.0;
    u_xlat10.xyz = (-u_xlat20.xyz) * unity_LightPosition[3].www + unity_LightPosition[3].xyz;
    u_xlat69 = dot(u_xlat10.xyz, u_xlat10.xyz);
    u_xlatb70 = unity_LightAtten[3].w<u_xlat69;
    u_xlatb49 = u_xlatb49 && u_xlatb70;
    u_xlat70 = unity_LightAtten[3].z * u_xlat69 + 1.0;
    u_xlat69 = max(u_xlat69, 9.99999997e-07);
    u_xlat69 = inversesqrt(u_xlat69);
    u_xlat70 = float(1.0) / u_xlat70;
    u_xlat70 = u_xlat70 * 0.5;
    u_xlat16_46 = (u_xlatb49) ? 0.0 : u_xlat70;
    u_xlat11.xyz = vec3(u_xlat69) * u_xlat10.xyz;
    u_xlat16_66 = dot(u_xlat3.xyz, u_xlat11.xyz);
    u_xlat16_66 = max(u_xlat16_66, 0.0);
    u_xlat16_8.xyz = vec3(u_xlat16_66) * _Color.xyz;
    u_xlatb49 = 0.0<u_xlat16_66;
    u_xlat16_8.xyz = u_xlat16_8.xyz * unity_LightColor[3].xyz;
    u_xlat16_8.xyz = vec3(u_xlat16_46) * u_xlat16_8.xyz;
    u_xlat16_8.xyz = min(u_xlat16_8.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_8.xyz = u_xlat16_5.xyz + u_xlat16_8.xyz;
    u_xlati63 = (u_xlatb29) ? 3 : u_xlati63;
    u_xlatb70 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb70 = u_xlatb29 && u_xlatb70;
    u_xlat16_5.xyz = (bool(u_xlatb70)) ? u_xlat16_8.xyz : u_xlat16_5.xyz;
    u_xlatb11 = unity_LightPosition[4].w!=0.0;
    u_xlat31.xyz = (-u_xlat20.xyz) * unity_LightPosition[4].www + unity_LightPosition[4].xyz;
    u_xlat12 = dot(u_xlat31.xyz, u_xlat31.xyz);
    u_xlatb32 = unity_LightAtten[4].w<u_xlat12;
    u_xlatb11 = u_xlatb11 && u_xlatb32;
    u_xlat32.x = unity_LightAtten[4].z * u_xlat12 + 1.0;
    u_xlat12 = max(u_xlat12, 9.99999997e-07);
    u_xlat12 = inversesqrt(u_xlat12);
    u_xlat32.x = float(1.0) / u_xlat32.x;
    u_xlat32.x = u_xlat32.x * 0.5;
    u_xlat16_66 = (u_xlatb11) ? 0.0 : u_xlat32.x;
    u_xlat32.xyz = u_xlat31.xyz * vec3(u_xlat12);
    u_xlat16_8.x = dot(u_xlat3.xyz, u_xlat32.xyz);
    u_xlat16_8.x = max(u_xlat16_8.x, 0.0);
    u_xlat16_28.xyz = u_xlat16_8.xxx * _Color.xyz;
    u_xlatb11 = 0.0<u_xlat16_8.x;
    u_xlat16_8.xyz = u_xlat16_28.xyz * unity_LightColor[4].xyz;
    u_xlat16_8.xyz = vec3(u_xlat16_66) * u_xlat16_8.xyz;
    u_xlat16_8.xyz = min(u_xlat16_8.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_8.xyz = u_xlat16_5.xyz + u_xlat16_8.xyz;
    u_xlati63 = (u_xlatb70) ? 4 : u_xlati63;
    u_xlatb32 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb32 = u_xlatb70 && u_xlatb32;
    u_xlat16_5.xyz = (bool(u_xlatb32)) ? u_xlat16_8.xyz : u_xlat16_5.xyz;
    u_xlat13.xyz = (-u_xlat20.xyz) * unity_LightPosition[5].www + unity_LightPosition[5].xyz;
    u_xlat52 = dot(u_xlat13.xyz, u_xlat13.xyz);
    u_xlatb72 = unity_LightAtten[5].w<u_xlat52;
    u_xlatb73 = unity_LightPosition[5].w!=0.0;
    u_xlatb72 = u_xlatb72 && u_xlatb73;
    u_xlat73 = unity_LightAtten[5].z * u_xlat52 + 1.0;
    u_xlat52 = max(u_xlat52, 9.99999997e-07);
    u_xlat52 = inversesqrt(u_xlat52);
    u_xlat73 = float(1.0) / u_xlat73;
    u_xlat73 = u_xlat73 * 0.5;
    u_xlat16_8.x = (u_xlatb72) ? 0.0 : u_xlat73;
    u_xlat14.xyz = vec3(u_xlat52) * u_xlat13.xyz;
    u_xlat16_28.x = dot(u_xlat3.xyz, u_xlat14.xyz);
    u_xlat16_28.x = max(u_xlat16_28.x, 0.0);
    u_xlat16_15.xyz = u_xlat16_28.xxx * _Color.xyz;
    u_xlatb72 = 0.0<u_xlat16_28.x;
    u_xlat16_28.xyz = u_xlat16_15.xyz * unity_LightColor[5].xyz;
    u_xlat16_28.xyz = u_xlat16_8.xxx * u_xlat16_28.xyz;
    u_xlat16_28.xyz = min(u_xlat16_28.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_28.xyz = u_xlat16_5.xyz + u_xlat16_28.xyz;
    u_xlati63 = (u_xlatb32) ? 5 : u_xlati63;
    u_xlatb73 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb73 = u_xlatb32 && u_xlatb73;
    u_xlat16_5.xyz = (bool(u_xlatb73)) ? u_xlat16_28.xyz : u_xlat16_5.xyz;
    u_xlat14.xyz = (-u_xlat20.xyz) * unity_LightPosition[6].www + unity_LightPosition[6].xyz;
    u_xlat74 = dot(u_xlat14.xyz, u_xlat14.xyz);
    u_xlatb16 = unity_LightAtten[6].w<u_xlat74;
    u_xlatb36 = unity_LightPosition[6].w!=0.0;
    u_xlatb16 = u_xlatb16 && u_xlatb36;
    u_xlat36 = unity_LightAtten[6].z * u_xlat74 + 1.0;
    u_xlat74 = max(u_xlat74, 9.99999997e-07);
    u_xlat74 = inversesqrt(u_xlat74);
    u_xlat36 = float(1.0) / u_xlat36;
    u_xlat36 = u_xlat36 * 0.5;
    u_xlat16_28.x = (u_xlatb16) ? 0.0 : u_xlat36;
    u_xlat16.xyz = vec3(u_xlat74) * u_xlat14.xyz;
    u_xlat16_48 = dot(u_xlat3.xyz, u_xlat16.xyz);
    u_xlat16_48 = max(u_xlat16_48, 0.0);
    u_xlat16_15.xyz = vec3(u_xlat16_48) * _Color.xyz;
    u_xlatb16 = 0.0<u_xlat16_48;
    u_xlat16_15.xyz = u_xlat16_15.xyz * unity_LightColor[6].xyz;
    u_xlat16_15.xyz = u_xlat16_28.xxx * u_xlat16_15.xyz;
    u_xlat16_15.xyz = min(u_xlat16_15.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_15.xyz = u_xlat16_5.xyz + u_xlat16_15.xyz;
    u_xlati63 = (u_xlatb73) ? 6 : u_xlati63;
    u_xlatb36 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb36 = u_xlatb73 && u_xlatb36;
    u_xlat16_5.xyz = (bool(u_xlatb36)) ? u_xlat16_15.xyz : u_xlat16_5.xyz;
    u_xlat17.xyz = (-u_xlat20.xyz) * unity_LightPosition[7].www + unity_LightPosition[7].xyz;
    u_xlat56 = dot(u_xlat17.xyz, u_xlat17.xyz);
    u_xlatb76 = unity_LightAtten[7].w<u_xlat56;
    u_xlatb77 = unity_LightPosition[7].w!=0.0;
    u_xlatb76 = u_xlatb76 && u_xlatb77;
    u_xlat77 = unity_LightAtten[7].z * u_xlat56 + 1.0;
    u_xlat56 = max(u_xlat56, 9.99999997e-07);
    u_xlat56 = inversesqrt(u_xlat56);
    u_xlat77 = float(1.0) / u_xlat77;
    u_xlat77 = u_xlat77 * 0.5;
    u_xlat16_48 = (u_xlatb76) ? 0.0 : u_xlat77;
    u_xlat18.xyz = vec3(u_xlat56) * u_xlat17.xyz;
    u_xlat16_68 = dot(u_xlat3.xyz, u_xlat18.xyz);
    u_xlat16_68 = max(u_xlat16_68, 0.0);
    u_xlat16_15.xyz = vec3(u_xlat16_68) * _Color.xyz;
    u_xlatb76 = 0.0<u_xlat16_68;
    u_xlat16_15.xyz = u_xlat16_15.xyz * unity_LightColor[7].xyz;
    u_xlat16_15.xyz = vec3(u_xlat16_48) * u_xlat16_15.xyz;
    u_xlat16_15.xyz = min(u_xlat16_15.xyz, vec3(1.0, 1.0, 1.0));
    u_xlat16_15.xyz = u_xlat16_5.xyz + u_xlat16_15.xyz;
    u_xlati63 = (u_xlatb36) ? 7 : u_xlati63;
    u_xlatb63 = u_xlati63<unity_VertexLightParams.x;
    u_xlatb63 = u_xlatb63 && u_xlatb36;
    vs_COLOR0.xyz = (bool(u_xlatb63)) ? u_xlat16_15.xyz : u_xlat16_5.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    u_xlat77 = dot(u_xlat20.xyz, u_xlat20.xyz);
    u_xlat18.x = inversesqrt(u_xlat77);
    u_xlat77 = sqrt(u_xlat77);
    u_xlat77 = u_xlat77 * unity_FogParams.x;
    u_xlat77 = u_xlat77 * (-u_xlat77);
    vs_TEXCOORD1 = exp2(u_xlat77);
    u_xlat20.xyz = u_xlat20.xyz * u_xlat18.xxx;
    u_xlat16_5.xyz = u_xlat4.xyz * vec3(u_xlat42) + (-u_xlat20.xyz);
    u_xlat16_68 = dot(u_xlat16_5.xyz, u_xlat16_5.xyz);
    u_xlat16_68 = inversesqrt(u_xlat16_68);
    u_xlat16_5.xyz = u_xlat16_5.xyz * vec3(u_xlat16_68);
    u_xlat16_5.x = dot(u_xlat3.xyz, u_xlat16_5.xyz);
    u_xlat16_5.x = max(u_xlat16_5.x, 0.0);
    u_xlat16_5.x = log2(u_xlat16_5.x);
    u_xlat16_25.x = _Shininess * 128.0;
    u_xlat16_5.x = u_xlat16_5.x * u_xlat16_25.x;
    u_xlat16_5.x = exp2(u_xlat16_5.x);
    u_xlat16_5.x = min(u_xlat16_5.x, 1.0);
    u_xlat16_5.x = u_xlat16_5.x * u_xlat16_6.x;
    u_xlat16_15.xyz = u_xlat16_5.xxx * unity_LightColor[0].xyz;
    u_xlat16_15.xyz = (bool(u_xlatb61)) ? u_xlat16_15.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_15.xyz = (bool(u_xlatb62)) ? u_xlat16_15.xyz : vec3(0.0, 0.0, 0.0);
    u_xlat16_19.xyz = u_xlat1.xyz * u_xlat2.xxx + (-u_xlat20.xyz);
    u_xlat16_5.x = dot(u_xlat16_19.xyz, u_xlat16_19.xyz);
    u_xlat16_5.x = inversesqrt(u_xlat16_5.x);
    u_xlat16_19.xyz = u_xlat16_5.xxx * u_xlat16_19.xyz;
    u_xlat16_5.x = dot(u_xlat3.xyz, u_xlat16_19.xyz);
    u_xlat16_5.x = max(u_xlat16_5.x, 0.0);
    u_xlat16_5.x = log2(u_xlat16_5.x);
    u_xlat16_5.x = u_xlat16_5.x * u_xlat16_25.x;
    u_xlat16_5.x = exp2(u_xlat16_5.x);
    u_xlat16_5.x = min(u_xlat16_5.x, 1.0);
    u_xlat16_5.x = u_xlat16_5.x * u_xlat16_65;
    u_xlat16_5.xzw = u_xlat16_5.xxx * unity_LightColor[1].xyz + u_xlat16_15.xyz;
    u_xlat16_5.xzw = (bool(u_xlatb22)) ? u_xlat16_5.xzw : u_xlat16_15.xyz;
    u_xlat16_5.xzw = (bool(u_xlatb64)) ? u_xlat16_5.xzw : u_xlat16_15.xyz;
    u_xlat16_15.xyz = u_xlat27.xyz * vec3(u_xlat9) + (-u_xlat20.xyz);
    u_xlat16_6.x = dot(u_xlat16_15.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_15.xyz = u_xlat16_6.xxx * u_xlat16_15.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_26.x;
    u_xlat16_15.xyz = u_xlat16_6.xxx * unity_LightColor[2].xyz + u_xlat16_5.xzw;
    u_xlat16_15.xyz = (bool(u_xlatb7)) ? u_xlat16_15.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb29)) ? u_xlat16_15.xyz : u_xlat16_5.xzw;
    u_xlat16_15.xyz = u_xlat10.xyz * vec3(u_xlat69) + (-u_xlat20.xyz);
    u_xlat16_6.x = dot(u_xlat16_15.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_15.xyz = u_xlat16_6.xxx * u_xlat16_15.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_46;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[3].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb49)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb70)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_6.xyz = u_xlat31.xyz * vec3(u_xlat12) + (-u_xlat20.xyz);
    u_xlat16_68 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_68 = inversesqrt(u_xlat16_68);
    u_xlat16_6.xyz = u_xlat16_6.xyz * vec3(u_xlat16_68);
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_66;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[4].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb11)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb32)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_6.xyz = u_xlat13.xyz * vec3(u_xlat52) + (-u_xlat20.xyz);
    u_xlat16_66 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_66 = inversesqrt(u_xlat16_66);
    u_xlat16_6.xyz = vec3(u_xlat16_66) * u_xlat16_6.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_8.x;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[5].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb72)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb73)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_6.xyz = u_xlat14.xyz * vec3(u_xlat74) + (-u_xlat20.xyz);
    u_xlat16_15.xyz = u_xlat17.xyz * vec3(u_xlat56) + (-u_xlat20.xyz);
    u_xlat16_66 = dot(u_xlat16_6.xyz, u_xlat16_6.xyz);
    u_xlat16_66 = inversesqrt(u_xlat16_66);
    u_xlat16_6.xyz = vec3(u_xlat16_66) * u_xlat16_6.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_6.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_6.x = exp2(u_xlat16_6.x);
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_28.x;
    u_xlat16_6.xyz = u_xlat16_6.xxx * unity_LightColor[6].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb16)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xzw = (bool(u_xlatb36)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_6.x = dot(u_xlat16_15.xyz, u_xlat16_15.xyz);
    u_xlat16_6.x = inversesqrt(u_xlat16_6.x);
    u_xlat16_6.xyz = u_xlat16_6.xxx * u_xlat16_15.xyz;
    u_xlat16_6.x = dot(u_xlat3.xyz, u_xlat16_6.xyz);
    u_xlat16_6.x = max(u_xlat16_6.x, 0.0);
    u_xlat16_6.x = log2(u_xlat16_6.x);
    u_xlat16_25.x = u_xlat16_25.x * u_xlat16_6.x;
    u_xlat16_25.x = exp2(u_xlat16_25.x);
    u_xlat16_25.x = min(u_xlat16_25.x, 1.0);
    u_xlat16_25.x = u_xlat16_25.x * u_xlat16_48;
    u_xlat16_6.xyz = u_xlat16_25.xxx * unity_LightColor[7].xyz + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (bool(u_xlatb76)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    u_xlat16_5.xyz = (bool(u_xlatb63)) ? u_xlat16_6.xyz : u_xlat16_5.xzw;
    vs_COLOR1.xyz = u_xlat16_5.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat1.wwww + u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz + (-unity_FogColor.xyz);
    SV_Target0.xyz = vec3(vs_TEXCOORD1) * u_xlat16_1.xyz + unity_FogColor.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "POINT" "STEREO_MULTIVIEW_ON" }
"// 6006 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "SPOT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	mediump vec4 unity_LightAtten[8];
uniform 	vec4 unity_SpotDirection[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD1;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
bool u_xlatb3;
vec3 u_xlat4;
bool u_xlatb4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump float u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
bool u_xlatb14;
bool u_xlatb15;
mediump vec3 u_xlat16_19;
mediump vec3 u_xlat16_20;
bool u_xlatb26;
float u_xlat33;
float u_xlat34;
int u_xlati34;
bool u_xlatb34;
float u_xlat35;
bool u_xlatb35;
float u_xlat36;
bool u_xlatb36;
float u_xlat37;
mediump float u_xlat16_40;
mediump float u_xlat16_42;
void main()
{
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat0.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat1.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat2.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat3.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[0].www + u_xlat4.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[1].www + u_xlat5.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].yyy;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].xxx + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].zzz + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_MatrixInvV[2].www + u_xlat6.xyz;
    u_xlat1.xyz = u_xlat1.xyz * in_POSITION0.yyy;
    u_xlat0.xyz = u_xlat0.xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat2.xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat3.xyz + u_xlat0.xyz;
    u_xlat1.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat1.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat1.z = dot(u_xlat6.xyz, in_NORMAL0.xyz);
    u_xlat33 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat1.xyz = vec3(u_xlat33) * u_xlat1.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat34 = inversesqrt(u_xlat33);
    u_xlat2.xyz = u_xlat0.xyz * vec3(u_xlat34);
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_40 = _Shininess * 128.0;
    u_xlatb34 = 0<unity_VertexLightParams.x;
    if(u_xlatb34){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[0].www + unity_LightPosition[0].xyz;
        u_xlat34 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat35 = unity_LightAtten[0].z * u_xlat34 + 1.0;
        u_xlat35 = float(1.0) / u_xlat35;
        u_xlatb36 = unity_LightPosition[0].w!=0.0;
        u_xlatb4 = unity_LightAtten[0].w<u_xlat34;
        u_xlatb36 = u_xlatb36 && u_xlatb4;
        u_xlat16_8 = (u_xlatb36) ? 0.0 : u_xlat35;
        u_xlat34 = max(u_xlat34, 9.99999997e-07);
        u_xlat34 = inversesqrt(u_xlat34);
        u_xlat4.xyz = vec3(u_xlat34) * u_xlat3.xyz;
        u_xlat35 = dot(u_xlat4.xyz, unity_SpotDirection[0].xyz);
        u_xlat35 = max(u_xlat35, 0.0);
        u_xlat16_19.x = u_xlat35 + (-unity_LightAtten[0].x);
        u_xlat16_19.x = u_xlat16_19.x * unity_LightAtten[0].y;
        u_xlat16_19.x = clamp(u_xlat16_19.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_19.x * u_xlat16_8;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_19.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_19.x = max(u_xlat16_19.x, 0.0);
        u_xlat16_9.xyz = u_xlat16_19.xxx * _Color.xyz;
        u_xlat16_9.xyz = u_xlat16_9.xyz * unity_LightColor[0].xyz;
        u_xlatb35 = 0.0<u_xlat16_19.x;
        u_xlat16_19.xyz = u_xlat3.xyz * vec3(u_xlat34) + (-u_xlat2.xyz);
        u_xlat16_42 = dot(u_xlat16_19.xyz, u_xlat16_19.xyz);
        u_xlat16_42 = inversesqrt(u_xlat16_42);
        u_xlat16_19.xyz = u_xlat16_19.xyz * vec3(u_xlat16_42);
        u_xlat16_19.x = dot(u_xlat1.xyz, u_xlat16_19.xyz);
        u_xlat16_19.x = max(u_xlat16_19.x, 0.0);
        u_xlat16_19.x = log2(u_xlat16_19.x);
        u_xlat16_19.x = u_xlat16_40 * u_xlat16_19.x;
        u_xlat16_19.x = exp2(u_xlat16_19.x);
        u_xlat16_19.x = min(u_xlat16_19.x, 1.0);
        u_xlat16_19.x = u_xlat16_19.x * u_xlat16_8;
        u_xlat16_19.xyz = u_xlat16_19.xxx * unity_LightColor[0].xyz;
        u_xlat16_19.xyz = (bool(u_xlatb35)) ? u_xlat16_19.xyz : vec3(0.0, 0.0, 0.0);
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_9.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 1;
    } else {
        u_xlat16_19.x = float(0.0);
        u_xlat16_19.y = float(0.0);
        u_xlat16_19.z = float(0.0);
        u_xlati34 = 0;
    }
    u_xlatb35 = u_xlati34<unity_VertexLightParams.x;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[1].www + unity_LightPosition[1].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[1].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[1].w!=0.0;
        u_xlatb26 = unity_LightAtten[1].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[1].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[1].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[1].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[1].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[1].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 2;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[2].www + unity_LightPosition[2].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[2].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[2].w!=0.0;
        u_xlatb26 = unity_LightAtten[2].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[2].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[2].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[2].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[2].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[2].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 3;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[3].www + unity_LightPosition[3].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[3].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[3].w!=0.0;
        u_xlatb26 = unity_LightAtten[3].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[3].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[3].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[3].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[3].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[3].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 4;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[4].www + unity_LightPosition[4].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[4].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[4].w!=0.0;
        u_xlatb26 = unity_LightAtten[4].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[4].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[4].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[4].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[4].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[4].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 5;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[5].www + unity_LightPosition[5].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[5].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[5].w!=0.0;
        u_xlatb26 = unity_LightAtten[5].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[5].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[5].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[5].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[5].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[5].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 6;
    }
    u_xlatb3 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat0.xyz) * unity_LightPosition[6].www + unity_LightPosition[6].xyz;
        u_xlat36 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat4.x = unity_LightAtten[6].z * u_xlat36 + 1.0;
        u_xlat4.x = float(1.0) / u_xlat4.x;
        u_xlatb15 = unity_LightPosition[6].w!=0.0;
        u_xlatb26 = unity_LightAtten[6].w<u_xlat36;
        u_xlatb15 = u_xlatb26 && u_xlatb15;
        u_xlat16_8 = (u_xlatb15) ? 0.0 : u_xlat4.x;
        u_xlat36 = max(u_xlat36, 9.99999997e-07);
        u_xlat36 = inversesqrt(u_xlat36);
        u_xlat4.xyz = vec3(u_xlat36) * u_xlat3.xyz;
        u_xlat37 = dot(u_xlat4.xyz, unity_SpotDirection[6].xyz);
        u_xlat37 = max(u_xlat37, 0.0);
        u_xlat16_9.x = u_xlat37 + (-unity_LightAtten[6].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[6].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[6].xyz;
        u_xlatb4 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat3.xyz * vec3(u_xlat36) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[6].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb4)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati34 = 7;
    }
    u_xlatb34 = u_xlati34<unity_VertexLightParams.x;
    u_xlatb34 = u_xlatb34 && u_xlatb35;
    if(u_xlatb34){
        u_xlat0.xyz = (-u_xlat0.xyz) * unity_LightPosition[7].www + unity_LightPosition[7].xyz;
        u_xlat34 = dot(u_xlat0.xyz, u_xlat0.xyz);
        u_xlat35 = unity_LightAtten[7].z * u_xlat34 + 1.0;
        u_xlat35 = float(1.0) / u_xlat35;
        u_xlatb3 = unity_LightPosition[7].w!=0.0;
        u_xlatb14 = unity_LightAtten[7].w<u_xlat34;
        u_xlatb3 = u_xlatb14 && u_xlatb3;
        u_xlat16_8 = (u_xlatb3) ? 0.0 : u_xlat35;
        u_xlat34 = max(u_xlat34, 9.99999997e-07);
        u_xlat34 = inversesqrt(u_xlat34);
        u_xlat3.xyz = u_xlat0.xyz * vec3(u_xlat34);
        u_xlat35 = dot(u_xlat3.xyz, unity_SpotDirection[7].xyz);
        u_xlat35 = max(u_xlat35, 0.0);
        u_xlat16_9.x = u_xlat35 + (-unity_LightAtten[7].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[7].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat3.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[7].xyz;
        u_xlatb35 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat0.xyz * vec3(u_xlat34) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_40 = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_40 = exp2(u_xlat16_40);
        u_xlat16_40 = min(u_xlat16_40, 1.0);
        u_xlat16_40 = u_xlat16_40 * u_xlat16_8;
        u_xlat16_10.xyz = vec3(u_xlat16_40) * unity_LightColor[7].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb35)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
    }
    vs_COLOR1.xyz = u_xlat16_19.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_COLOR0.xyz = u_xlat16_7.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0.x = sqrt(u_xlat33);
    u_xlat0.x = u_xlat0.x * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD1 = exp2(u_xlat0.x);
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz + (-unity_FogColor.xyz);
    SV_Target0.xyz = vec3(vs_TEXCOORD1) * u_xlat16_1.xyz + unity_FogColor.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "SPOT" }
"// 5807 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "SPOT" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 unity_LightPosition[8];
uniform 	mediump vec4 unity_LightAtten[8];
uniform 	vec4 unity_SpotDirection[8];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 glstate_lightmodel_ambient;
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _Color;
uniform 	mediump vec4 _SpecColor;
uniform 	mediump vec4 _Emission;
uniform 	mediump float _Shininess;
uniform 	ivec4 unity_VertexLightParams;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec3 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec3 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out mediump vec3 vs_COLOR1;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
vec3 u_xlat3;
bool u_xlatb3;
vec3 u_xlat4;
bool u_xlatb4;
vec3 u_xlat5;
vec3 u_xlat6;
mediump vec3 u_xlat16_7;
mediump float u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
vec3 u_xlat11;
vec3 u_xlat14;
bool u_xlatb14;
vec3 u_xlat15;
bool u_xlatb15;
mediump vec3 u_xlat16_19;
mediump vec3 u_xlat16_20;
bool u_xlatb25;
bool u_xlatb26;
float u_xlat34;
float u_xlat35;
int u_xlati35;
bool u_xlatb35;
float u_xlat36;
bool u_xlatb36;
bool u_xlatb37;
mediump float u_xlat16_40;
mediump float u_xlat16_42;
void main()
{
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat11.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat11.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].xxx + u_xlat11.xyz;
    u_xlat11.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].zzz + u_xlat11.xyz;
    u_xlat11.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[0].www + u_xlat11.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[1].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[1].www + u_xlat1.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].zzz + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[2].www + u_xlat2.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 1)].xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati0].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].xxx + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 2)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].zzz + u_xlat3.xyz;
    u_xlat3.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati0 + 3)].xyz * hlslcc_mtx4x4unity_ObjectToWorld[3].www + u_xlat3.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].yyy;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati0].www + u_xlat4.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].yyy;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].xxx + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].zzz + u_xlat5.xyz;
    u_xlat5.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 1)].www + u_xlat5.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[1].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].yyy;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].xxx + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].zzz + u_xlat6.xyz;
    u_xlat6.xyz = hlslcc_mtx4x4unity_WorldToObject[3].xyz * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati0 + 2)].www + u_xlat6.xyz;
    u_xlat1.xyz = u_xlat1.xyz * in_POSITION0.yyy;
    u_xlat11.xyz = u_xlat11.xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat11.xyz = u_xlat2.xyz * in_POSITION0.zzz + u_xlat11.xyz;
    u_xlat11.xyz = u_xlat3.xyz + u_xlat11.xyz;
    u_xlat1.x = dot(u_xlat4.xyz, in_NORMAL0.xyz);
    u_xlat1.y = dot(u_xlat5.xyz, in_NORMAL0.xyz);
    u_xlat1.z = dot(u_xlat6.xyz, in_NORMAL0.xyz);
    u_xlat34 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat34 = inversesqrt(u_xlat34);
    u_xlat1.xyz = vec3(u_xlat34) * u_xlat1.xyz;
    u_xlat34 = dot(u_xlat11.xyz, u_xlat11.xyz);
    u_xlat2.x = inversesqrt(u_xlat34);
    u_xlat2.xyz = u_xlat11.xyz * u_xlat2.xxx;
    u_xlat16_7.xyz = _Color.xyz * glstate_lightmodel_ambient.xyz + _Emission.xyz;
    u_xlat16_40 = _Shininess * 128.0;
    u_xlatb35 = 0<unity_VertexLightParams.x;
    if(u_xlatb35){
        u_xlat3.xyz = (-u_xlat11.xyz) * unity_LightPosition[0].www + unity_LightPosition[0].xyz;
        u_xlat35 = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat36 = unity_LightAtten[0].z * u_xlat35 + 1.0;
        u_xlat36 = float(1.0) / u_xlat36;
        u_xlatb4 = unity_LightPosition[0].w!=0.0;
        u_xlatb15 = unity_LightAtten[0].w<u_xlat35;
        u_xlatb4 = u_xlatb15 && u_xlatb4;
        u_xlat16_8 = (u_xlatb4) ? 0.0 : u_xlat36;
        u_xlat35 = max(u_xlat35, 9.99999997e-07);
        u_xlat35 = inversesqrt(u_xlat35);
        u_xlat4.xyz = vec3(u_xlat35) * u_xlat3.xyz;
        u_xlat36 = dot(u_xlat4.xyz, unity_SpotDirection[0].xyz);
        u_xlat36 = max(u_xlat36, 0.0);
        u_xlat16_19.x = u_xlat36 + (-unity_LightAtten[0].x);
        u_xlat16_19.x = u_xlat16_19.x * unity_LightAtten[0].y;
        u_xlat16_19.x = clamp(u_xlat16_19.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_19.x * u_xlat16_8;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_19.x = dot(u_xlat1.xyz, u_xlat4.xyz);
        u_xlat16_19.x = max(u_xlat16_19.x, 0.0);
        u_xlat16_9.xyz = u_xlat16_19.xxx * _Color.xyz;
        u_xlat16_9.xyz = u_xlat16_9.xyz * unity_LightColor[0].xyz;
        u_xlatb36 = 0.0<u_xlat16_19.x;
        u_xlat16_19.xyz = u_xlat3.xyz * vec3(u_xlat35) + (-u_xlat2.xyz);
        u_xlat16_42 = dot(u_xlat16_19.xyz, u_xlat16_19.xyz);
        u_xlat16_42 = inversesqrt(u_xlat16_42);
        u_xlat16_19.xyz = u_xlat16_19.xyz * vec3(u_xlat16_42);
        u_xlat16_19.x = dot(u_xlat1.xyz, u_xlat16_19.xyz);
        u_xlat16_19.x = max(u_xlat16_19.x, 0.0);
        u_xlat16_19.x = log2(u_xlat16_19.x);
        u_xlat16_19.x = u_xlat16_40 * u_xlat16_19.x;
        u_xlat16_19.x = exp2(u_xlat16_19.x);
        u_xlat16_19.x = min(u_xlat16_19.x, 1.0);
        u_xlat16_19.x = u_xlat16_19.x * u_xlat16_8;
        u_xlat16_19.xyz = u_xlat16_19.xxx * unity_LightColor[0].xyz;
        u_xlat16_19.xyz = (bool(u_xlatb36)) ? u_xlat16_19.xyz : vec3(0.0, 0.0, 0.0);
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_9.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati35 = 1;
    } else {
        u_xlat16_19.x = float(0.0);
        u_xlat16_19.y = float(0.0);
        u_xlat16_19.z = float(0.0);
        u_xlati35 = 0;
    }
    u_xlatb3 = u_xlati35<unity_VertexLightParams.x;
    if(u_xlatb3){
        u_xlat14.xyz = (-u_xlat11.xyz) * unity_LightPosition[1].www + unity_LightPosition[1].xyz;
        u_xlat4.x = dot(u_xlat14.xyz, u_xlat14.xyz);
        u_xlat15.x = unity_LightAtten[1].z * u_xlat4.x + 1.0;
        u_xlat15.x = float(1.0) / u_xlat15.x;
        u_xlatb26 = unity_LightPosition[1].w!=0.0;
        u_xlatb37 = unity_LightAtten[1].w<u_xlat4.x;
        u_xlatb26 = u_xlatb37 && u_xlatb26;
        u_xlat16_8 = (u_xlatb26) ? 0.0 : u_xlat15.x;
        u_xlat4.x = max(u_xlat4.x, 9.99999997e-07);
        u_xlat4.x = inversesqrt(u_xlat4.x);
        u_xlat15.xyz = u_xlat14.xyz * u_xlat4.xxx;
        u_xlat5.x = dot(u_xlat15.xyz, unity_SpotDirection[1].xyz);
        u_xlat5.x = max(u_xlat5.x, 0.0);
        u_xlat16_9.x = u_xlat5.x + (-unity_LightAtten[1].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[1].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat15.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[1].xyz;
        u_xlatb15 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat14.xyz * u_xlat4.xxx + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[1].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb15)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati35 = 2;
    }
    u_xlatb14 = u_xlati35<unity_VertexLightParams.x;
    u_xlatb3 = u_xlatb14 && u_xlatb3;
    if(u_xlatb3){
        u_xlat14.xyz = (-u_xlat11.xyz) * unity_LightPosition[2].www + unity_LightPosition[2].xyz;
        u_xlat4.x = dot(u_xlat14.xyz, u_xlat14.xyz);
        u_xlat15.x = unity_LightAtten[2].z * u_xlat4.x + 1.0;
        u_xlat15.x = float(1.0) / u_xlat15.x;
        u_xlatb26 = unity_LightPosition[2].w!=0.0;
        u_xlatb37 = unity_LightAtten[2].w<u_xlat4.x;
        u_xlatb26 = u_xlatb37 && u_xlatb26;
        u_xlat16_8 = (u_xlatb26) ? 0.0 : u_xlat15.x;
        u_xlat4.x = max(u_xlat4.x, 9.99999997e-07);
        u_xlat4.x = inversesqrt(u_xlat4.x);
        u_xlat15.xyz = u_xlat14.xyz * u_xlat4.xxx;
        u_xlat5.x = dot(u_xlat15.xyz, unity_SpotDirection[2].xyz);
        u_xlat5.x = max(u_xlat5.x, 0.0);
        u_xlat16_9.x = u_xlat5.x + (-unity_LightAtten[2].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[2].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat15.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[2].xyz;
        u_xlatb15 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat14.xyz * u_xlat4.xxx + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[2].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb15)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati35 = 3;
    }
    u_xlatb14 = u_xlati35<unity_VertexLightParams.x;
    u_xlatb3 = u_xlatb14 && u_xlatb3;
    if(u_xlatb3){
        u_xlat14.xyz = (-u_xlat11.xyz) * unity_LightPosition[3].www + unity_LightPosition[3].xyz;
        u_xlat4.x = dot(u_xlat14.xyz, u_xlat14.xyz);
        u_xlat15.x = unity_LightAtten[3].z * u_xlat4.x + 1.0;
        u_xlat15.x = float(1.0) / u_xlat15.x;
        u_xlatb26 = unity_LightPosition[3].w!=0.0;
        u_xlatb37 = unity_LightAtten[3].w<u_xlat4.x;
        u_xlatb26 = u_xlatb37 && u_xlatb26;
        u_xlat16_8 = (u_xlatb26) ? 0.0 : u_xlat15.x;
        u_xlat4.x = max(u_xlat4.x, 9.99999997e-07);
        u_xlat4.x = inversesqrt(u_xlat4.x);
        u_xlat15.xyz = u_xlat14.xyz * u_xlat4.xxx;
        u_xlat5.x = dot(u_xlat15.xyz, unity_SpotDirection[3].xyz);
        u_xlat5.x = max(u_xlat5.x, 0.0);
        u_xlat16_9.x = u_xlat5.x + (-unity_LightAtten[3].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[3].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat15.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[3].xyz;
        u_xlatb15 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat14.xyz * u_xlat4.xxx + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[3].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb15)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati35 = 4;
    }
    u_xlatb14 = u_xlati35<unity_VertexLightParams.x;
    u_xlatb3 = u_xlatb14 && u_xlatb3;
    if(u_xlatb3){
        u_xlat14.xyz = (-u_xlat11.xyz) * unity_LightPosition[4].www + unity_LightPosition[4].xyz;
        u_xlat4.x = dot(u_xlat14.xyz, u_xlat14.xyz);
        u_xlat15.x = unity_LightAtten[4].z * u_xlat4.x + 1.0;
        u_xlat15.x = float(1.0) / u_xlat15.x;
        u_xlatb26 = unity_LightPosition[4].w!=0.0;
        u_xlatb37 = unity_LightAtten[4].w<u_xlat4.x;
        u_xlatb26 = u_xlatb37 && u_xlatb26;
        u_xlat16_8 = (u_xlatb26) ? 0.0 : u_xlat15.x;
        u_xlat4.x = max(u_xlat4.x, 9.99999997e-07);
        u_xlat4.x = inversesqrt(u_xlat4.x);
        u_xlat15.xyz = u_xlat14.xyz * u_xlat4.xxx;
        u_xlat5.x = dot(u_xlat15.xyz, unity_SpotDirection[4].xyz);
        u_xlat5.x = max(u_xlat5.x, 0.0);
        u_xlat16_9.x = u_xlat5.x + (-unity_LightAtten[4].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[4].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat15.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[4].xyz;
        u_xlatb15 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat14.xyz * u_xlat4.xxx + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[4].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb15)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati35 = 5;
    }
    u_xlatb14 = u_xlati35<unity_VertexLightParams.x;
    u_xlatb3 = u_xlatb14 && u_xlatb3;
    if(u_xlatb3){
        u_xlat14.xyz = (-u_xlat11.xyz) * unity_LightPosition[5].www + unity_LightPosition[5].xyz;
        u_xlat4.x = dot(u_xlat14.xyz, u_xlat14.xyz);
        u_xlat15.x = unity_LightAtten[5].z * u_xlat4.x + 1.0;
        u_xlat15.x = float(1.0) / u_xlat15.x;
        u_xlatb26 = unity_LightPosition[5].w!=0.0;
        u_xlatb37 = unity_LightAtten[5].w<u_xlat4.x;
        u_xlatb26 = u_xlatb37 && u_xlatb26;
        u_xlat16_8 = (u_xlatb26) ? 0.0 : u_xlat15.x;
        u_xlat4.x = max(u_xlat4.x, 9.99999997e-07);
        u_xlat4.x = inversesqrt(u_xlat4.x);
        u_xlat15.xyz = u_xlat14.xyz * u_xlat4.xxx;
        u_xlat5.x = dot(u_xlat15.xyz, unity_SpotDirection[5].xyz);
        u_xlat5.x = max(u_xlat5.x, 0.0);
        u_xlat16_9.x = u_xlat5.x + (-unity_LightAtten[5].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[5].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat15.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[5].xyz;
        u_xlatb15 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat14.xyz * u_xlat4.xxx + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[5].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb15)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati35 = 6;
    }
    u_xlatb14 = u_xlati35<unity_VertexLightParams.x;
    u_xlatb3 = u_xlatb14 && u_xlatb3;
    if(u_xlatb3){
        u_xlat14.xyz = (-u_xlat11.xyz) * unity_LightPosition[6].www + unity_LightPosition[6].xyz;
        u_xlat4.x = dot(u_xlat14.xyz, u_xlat14.xyz);
        u_xlat15.x = unity_LightAtten[6].z * u_xlat4.x + 1.0;
        u_xlat15.x = float(1.0) / u_xlat15.x;
        u_xlatb26 = unity_LightPosition[6].w!=0.0;
        u_xlatb37 = unity_LightAtten[6].w<u_xlat4.x;
        u_xlatb26 = u_xlatb37 && u_xlatb26;
        u_xlat16_8 = (u_xlatb26) ? 0.0 : u_xlat15.x;
        u_xlat4.x = max(u_xlat4.x, 9.99999997e-07);
        u_xlat4.x = inversesqrt(u_xlat4.x);
        u_xlat15.xyz = u_xlat14.xyz * u_xlat4.xxx;
        u_xlat5.x = dot(u_xlat15.xyz, unity_SpotDirection[6].xyz);
        u_xlat5.x = max(u_xlat5.x, 0.0);
        u_xlat16_9.x = u_xlat5.x + (-unity_LightAtten[6].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[6].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat15.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[6].xyz;
        u_xlatb15 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat14.xyz * u_xlat4.xxx + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_9.x = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_9.x = exp2(u_xlat16_9.x);
        u_xlat16_9.x = min(u_xlat16_9.x, 1.0);
        u_xlat16_9.x = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat16_9.xxx * unity_LightColor[6].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb15)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
        u_xlati35 = 7;
    }
    u_xlatb35 = u_xlati35<unity_VertexLightParams.x;
    u_xlatb35 = u_xlatb35 && u_xlatb3;
    if(u_xlatb35){
        u_xlat11.xyz = (-u_xlat11.xyz) * unity_LightPosition[7].www + unity_LightPosition[7].xyz;
        u_xlat35 = dot(u_xlat11.xyz, u_xlat11.xyz);
        u_xlat3.x = unity_LightAtten[7].z * u_xlat35 + 1.0;
        u_xlat3.x = float(1.0) / u_xlat3.x;
        u_xlatb14 = unity_LightPosition[7].w!=0.0;
        u_xlatb25 = unity_LightAtten[7].w<u_xlat35;
        u_xlatb14 = u_xlatb25 && u_xlatb14;
        u_xlat16_8 = (u_xlatb14) ? 0.0 : u_xlat3.x;
        u_xlat35 = max(u_xlat35, 9.99999997e-07);
        u_xlat35 = inversesqrt(u_xlat35);
        u_xlat3.xyz = u_xlat11.xyz * vec3(u_xlat35);
        u_xlat36 = dot(u_xlat3.xyz, unity_SpotDirection[7].xyz);
        u_xlat36 = max(u_xlat36, 0.0);
        u_xlat16_9.x = u_xlat36 + (-unity_LightAtten[7].x);
        u_xlat16_9.x = u_xlat16_9.x * unity_LightAtten[7].y;
        u_xlat16_9.x = clamp(u_xlat16_9.x, 0.0, 1.0);
        u_xlat16_8 = u_xlat16_8 * u_xlat16_9.x;
        u_xlat16_8 = u_xlat16_8 * 0.5;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat3.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_20.xyz = u_xlat16_9.xxx * _Color.xyz;
        u_xlat16_20.xyz = u_xlat16_20.xyz * unity_LightColor[7].xyz;
        u_xlatb3 = 0.0<u_xlat16_9.x;
        u_xlat16_10.xyz = u_xlat11.xyz * vec3(u_xlat35) + (-u_xlat2.xyz);
        u_xlat16_9.x = dot(u_xlat16_10.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = inversesqrt(u_xlat16_9.x);
        u_xlat16_10.xyz = u_xlat16_9.xxx * u_xlat16_10.xyz;
        u_xlat16_9.x = dot(u_xlat1.xyz, u_xlat16_10.xyz);
        u_xlat16_9.x = max(u_xlat16_9.x, 0.0);
        u_xlat16_9.x = log2(u_xlat16_9.x);
        u_xlat16_40 = u_xlat16_40 * u_xlat16_9.x;
        u_xlat16_40 = exp2(u_xlat16_40);
        u_xlat16_40 = min(u_xlat16_40, 1.0);
        u_xlat16_40 = u_xlat16_40 * u_xlat16_8;
        u_xlat16_10.xyz = vec3(u_xlat16_40) * unity_LightColor[7].xyz + u_xlat16_19.xyz;
        u_xlat16_19.xyz = (bool(u_xlatb3)) ? u_xlat16_10.xyz : u_xlat16_19.xyz;
        u_xlat16_9.xyz = vec3(u_xlat16_8) * u_xlat16_20.xyz;
        u_xlat16_9.xyz = min(u_xlat16_9.xyz, vec3(1.0, 1.0, 1.0));
        u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_9.xyz;
    }
    vs_COLOR1.xyz = u_xlat16_19.xyz * _SpecColor.xyz;
    vs_COLOR1.xyz = clamp(vs_COLOR1.xyz, 0.0, 1.0);
    vs_COLOR0.xyz = u_xlat16_7.xyz;
    vs_COLOR0.xyz = clamp(vs_COLOR0.xyz, 0.0, 1.0);
    vs_COLOR0.w = _Color.w;
    vs_COLOR0.w = clamp(vs_COLOR0.w, 0.0, 1.0);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat11.x = sqrt(u_xlat34);
    u_xlat11.x = u_xlat11.x * unity_FogParams.x;
    u_xlat11.x = u_xlat11.x * (-u_xlat11.x);
    vs_TEXCOORD1 = exp2(u_xlat11.x);
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat1.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat1.wwww + u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump  vec4 vs_COLOR0;
in mediump  vec3 vs_COLOR1;
in highp  vec2 vs_TEXCOORD0;
in mediump  float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = u_xlat16_0.xyz * vs_COLOR0.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.0, 2.0, 2.0) + vs_COLOR1.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz + (-unity_FogColor.xyz);
    SV_Target0.xyz = vec3(vs_TEXCOORD1) * u_xlat16_1.xyz + unity_FogColor.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "SPOT" "STEREO_MULTIVIEW_ON" }
"// 6229 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
 Pass {
  LOD 100
  Tags { "LIGHTMODE" = "VertexLM" "RenderType" = "Opaque" }
  GpuProgramID 43306
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_LightmapST;
uniform 	vec4 unity_Lightmap_ST;
uniform 	vec4 _MainTex_ST;
in highp vec3 in_POSITION0;
in highp vec3 in_TEXCOORD1;
in highp vec3 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
highp vec2 vs_TEXCOORD1;
out highp vec2 vs_TEXCOORD2;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
    vs_TEXCOORD1.xy = in_TEXCOORD1.xy * unity_Lightmap_ST.xy + unity_Lightmap_ST.zw;
    vs_TEXCOORD2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_Lightmap_HDR;
uniform 	mediump vec4 _Color;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D unity_Lightmap;
in highp  vec2 vs_TEXCOORD0;
in highp  vec2 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump vec3 u_xlat16_1;
mediump float u_xlat16_6;
void main()
{
    u_xlat16_0 = texture(unity_Lightmap, vs_TEXCOORD0.xy);
    u_xlat16_6 = log2(u_xlat16_0.w);
    u_xlat16_6 = u_xlat16_6 * unity_Lightmap_HDR.y;
    u_xlat16_6 = exp2(u_xlat16_6);
    u_xlat16_6 = u_xlat16_6 * unity_Lightmap_HDR.x;
    u_xlat16_0.xyz = u_xlat16_0.xyz * vec3(u_xlat16_6);
    u_xlat16_0.xyz = u_xlat16_0.xyz * _Color.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD2.xy).xyz;
    SV_Target0.xyz = u_xlat16_0.xyz * u_xlat16_1.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 1857 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 unity_LightmapST;
uniform 	vec4 unity_Lightmap_ST;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec3 in_POSITION0;
in highp vec3 in_TEXCOORD1;
in highp vec3 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
highp vec2 vs_TEXCOORD1;
out highp vec2 vs_TEXCOORD2;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati1;
vec4 u_xlat2;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
    vs_TEXCOORD1.xy = in_TEXCOORD1.xy * unity_Lightmap_ST.xy + unity_Lightmap_ST.zw;
    vs_TEXCOORD2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlati1 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati1] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 2)] * u_xlat0.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 3)] * u_xlat0.wwww + u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_Lightmap_HDR;
uniform 	mediump vec4 _Color;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D unity_Lightmap;
in highp  vec2 vs_TEXCOORD0;
in highp  vec2 vs_TEXCOORD2;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump vec3 u_xlat16_1;
mediump float u_xlat16_6;
void main()
{
    u_xlat16_0 = texture(unity_Lightmap, vs_TEXCOORD0.xy);
    u_xlat16_6 = log2(u_xlat16_0.w);
    u_xlat16_6 = u_xlat16_6 * unity_Lightmap_HDR.y;
    u_xlat16_6 = exp2(u_xlat16_6);
    u_xlat16_6 = u_xlat16_6 * unity_Lightmap_HDR.x;
    u_xlat16_0.xyz = u_xlat16_0.xyz * vec3(u_xlat16_6);
    u_xlat16_0.xyz = u_xlat16_0.xyz * _Color.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD2.xy).xyz;
    SV_Target0.xyz = u_xlat16_0.xyz * u_xlat16_1.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 2160 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 unity_LightmapST;
uniform 	vec4 unity_Lightmap_ST;
uniform 	vec4 _MainTex_ST;
in highp vec3 in_POSITION0;
in highp vec3 in_TEXCOORD1;
in highp vec3 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
highp vec2 vs_TEXCOORD1;
out highp vec2 vs_TEXCOORD2;
out mediump float vs_TEXCOORD3;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
    vs_TEXCOORD1.xy = in_TEXCOORD1.xy * unity_Lightmap_ST.xy + unity_Lightmap_ST.zw;
    vs_TEXCOORD2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[3].xyz * u_xlat0.www + u_xlat1.xyz;
    u_xlat1.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat1.x = sqrt(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * unity_FogParams.x;
    u_xlat1.x = u_xlat1.x * (-u_xlat1.x);
    vs_TEXCOORD3 = exp2(u_xlat1.x);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 unity_Lightmap_HDR;
uniform 	mediump vec4 _Color;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D unity_Lightmap;
in highp  vec2 vs_TEXCOORD0;
in highp  vec2 vs_TEXCOORD2;
in mediump  float vs_TEXCOORD3;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump vec3 u_xlat16_1;
mediump float u_xlat16_6;
void main()
{
    u_xlat16_0 = texture(unity_Lightmap, vs_TEXCOORD0.xy);
    u_xlat16_6 = log2(u_xlat16_0.w);
    u_xlat16_6 = u_xlat16_6 * unity_Lightmap_HDR.y;
    u_xlat16_6 = exp2(u_xlat16_6);
    u_xlat16_6 = u_xlat16_6 * unity_Lightmap_HDR.x;
    u_xlat16_0.xyz = u_xlat16_0.xyz * vec3(u_xlat16_6);
    u_xlat16_0.xyz = u_xlat16_0.xyz * _Color.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD2.xy).xyz;
    u_xlat16_0.xyz = u_xlat16_1.xyz * u_xlat16_0.xyz + (-unity_FogColor.xyz);
    SV_Target0.xyz = vec3(vs_TEXCOORD3) * u_xlat16_0.xyz + unity_FogColor.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" }
"// 2538 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 unity_FogParams;
uniform 	vec4 unity_LightmapST;
uniform 	vec4 unity_Lightmap_ST;
uniform 	vec4 _MainTex_ST;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec3 in_POSITION0;
in highp vec3 in_TEXCOORD1;
in highp vec3 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
highp vec2 vs_TEXCOORD1;
out highp vec2 vs_TEXCOORD2;
out mediump float vs_TEXCOORD3;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati1;
vec4 u_xlat2;
vec3 u_xlat4;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
    vs_TEXCOORD1.xy = in_TEXCOORD1.xy * unity_Lightmap_ST.xy + unity_Lightmap_ST.zw;
    vs_TEXCOORD2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlati1 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat4.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati1 + 1)].xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati1].xyz * u_xlat0.xxx + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati1 + 2)].xyz * u_xlat0.zzz + u_xlat4.xyz;
    u_xlat4.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati1 + 3)].xyz * u_xlat0.www + u_xlat4.xyz;
    u_xlat4.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat4.x = sqrt(u_xlat4.x);
    u_xlat4.x = u_xlat4.x * unity_FogParams.x;
    u_xlat4.x = u_xlat4.x * (-u_xlat4.x);
    vs_TEXCOORD3 = exp2(u_xlat4.x);
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati1] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 2)] * u_xlat0.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati1 + 3)] * u_xlat0.wwww + u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	mediump vec4 unity_FogColor;
uniform 	mediump vec4 unity_Lightmap_HDR;
uniform 	mediump vec4 _Color;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D unity_Lightmap;
in highp  vec2 vs_TEXCOORD0;
in highp  vec2 vs_TEXCOORD2;
in mediump  float vs_TEXCOORD3;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump vec3 u_xlat16_1;
mediump float u_xlat16_6;
void main()
{
    u_xlat16_0 = texture(unity_Lightmap, vs_TEXCOORD0.xy);
    u_xlat16_6 = log2(u_xlat16_0.w);
    u_xlat16_6 = u_xlat16_6 * unity_Lightmap_HDR.y;
    u_xlat16_6 = exp2(u_xlat16_6);
    u_xlat16_6 = u_xlat16_6 * unity_Lightmap_HDR.x;
    u_xlat16_0.xyz = u_xlat16_0.xyz * vec3(u_xlat16_6);
    u_xlat16_0.xyz = u_xlat16_0.xyz * _Color.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD2.xy).xyz;
    u_xlat16_0.xyz = u_xlat16_1.xyz * u_xlat16_0.xyz + (-unity_FogColor.xyz);
    SV_Target0.xyz = vec3(vs_TEXCOORD3) * u_xlat16_0.xyz + unity_FogColor.xyz;
    SV_Target0.w = 1.0;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 2772 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
 Pass {
 Name "ShadowCaster"
  LOD 100
  Tags { "LIGHTMODE" = "SHADOWCASTER" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
  GpuProgramID 107013
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SHADOWS_DEPTH" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_LightShadowBias;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
float u_xlat6;
float u_xlat9;
bool u_xlatb9;
void main()
{
    u_xlat0.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat0.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat0.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat0.xyz = vec3(u_xlat9) * u_xlat0.xyz;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2.xyz = (-u_xlat1.xyz) * _WorldSpaceLightPos0.www + _WorldSpaceLightPos0.xyz;
    u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
    u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat9 = (-u_xlat9) * u_xlat9 + 1.0;
    u_xlat9 = sqrt(u_xlat9);
    u_xlat9 = u_xlat9 * unity_LightShadowBias.z;
    u_xlat0.xyz = (-u_xlat0.xyz) * vec3(u_xlat9) + u_xlat1.xyz;
    u_xlatb9 = unity_LightShadowBias.z!=0.0;
    u_xlat0.xyz = (bool(u_xlatb9)) ? u_xlat0.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    u_xlat1.x = unity_LightShadowBias.x / u_xlat0.w;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.z + u_xlat1.x;
    u_xlat1.x = max((-u_xlat0.w), u_xlat6);
    gl_Position.xyw = u_xlat0.xyw;
    u_xlat0.x = (-u_xlat6) + u_xlat1.x;
    gl_Position.z = unity_LightShadowBias.y * u_xlat0.x + u_xlat6;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
layout(location = 0) out highp vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SHADOWS_DEPTH" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_LightShadowBias;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
float u_xlat6;
float u_xlat9;
int u_xlati9;
bool u_xlatb9;
void main()
{
    u_xlat0.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat0.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat0.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat0.xyz = vec3(u_xlat9) * u_xlat0.xyz;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2.xyz = (-u_xlat1.xyz) * _WorldSpaceLightPos0.www + _WorldSpaceLightPos0.xyz;
    u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
    u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat9 = (-u_xlat9) * u_xlat9 + 1.0;
    u_xlat9 = sqrt(u_xlat9);
    u_xlat9 = u_xlat9 * unity_LightShadowBias.z;
    u_xlat0.xyz = (-u_xlat0.xyz) * vec3(u_xlat9) + u_xlat1.xyz;
    u_xlatb9 = unity_LightShadowBias.z!=0.0;
    u_xlat0.xyz = (bool(u_xlatb9)) ? u_xlat0.xyz : u_xlat1.xyz;
    u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati9] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 2)] * u_xlat0.zzzz + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat1.x = unity_LightShadowBias.x / u_xlat0.w;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.z + u_xlat1.x;
    u_xlat1.x = max((-u_xlat0.w), u_xlat6);
    gl_Position.xyw = u_xlat0.xyw;
    u_xlat0.x = (-u_xlat6) + u_xlat1.x;
    gl_Position.z = unity_LightShadowBias.y * u_xlat0.x + u_xlat6;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
layout(location = 0) out highp vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SHADOWS_CUBE" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_LightShadowBias;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
float u_xlat9;
bool u_xlatb9;
void main()
{
    u_xlat0.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat0.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat0.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat0.xyz = vec3(u_xlat9) * u_xlat0.xyz;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2.xyz = (-u_xlat1.xyz) * _WorldSpaceLightPos0.www + _WorldSpaceLightPos0.xyz;
    u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
    u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat9 = (-u_xlat9) * u_xlat9 + 1.0;
    u_xlat9 = sqrt(u_xlat9);
    u_xlat9 = u_xlat9 * unity_LightShadowBias.z;
    u_xlat0.xyz = (-u_xlat0.xyz) * vec3(u_xlat9) + u_xlat1.xyz;
    u_xlatb9 = unity_LightShadowBias.z!=0.0;
    u_xlat0.xyz = (bool(u_xlatb9)) ? u_xlat0.xyz : u_xlat1.xyz;
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    u_xlat1.x = max((-u_xlat0.w), u_xlat0.z);
    u_xlat1.x = (-u_xlat0.z) + u_xlat1.x;
    gl_Position.z = unity_LightShadowBias.y * u_xlat1.x + u_xlat0.z;
    gl_Position.xyw = u_xlat0.xyw;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
layout(location = 0) out highp vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SHADOWS_CUBE" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_LightShadowBias;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
float u_xlat9;
int u_xlati9;
bool u_xlatb9;
void main()
{
    u_xlat0.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat0.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat0.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat0.xyz = vec3(u_xlat9) * u_xlat0.xyz;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2.xyz = (-u_xlat1.xyz) * _WorldSpaceLightPos0.www + _WorldSpaceLightPos0.xyz;
    u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
    u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlat9 = (-u_xlat9) * u_xlat9 + 1.0;
    u_xlat9 = sqrt(u_xlat9);
    u_xlat9 = u_xlat9 * unity_LightShadowBias.z;
    u_xlat0.xyz = (-u_xlat0.xyz) * vec3(u_xlat9) + u_xlat1.xyz;
    u_xlatb9 = unity_LightShadowBias.z!=0.0;
    u_xlat0.xyz = (bool(u_xlatb9)) ? u_xlat0.xyz : u_xlat1.xyz;
    u_xlati9 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati9] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 2)] * u_xlat0.zzzz + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati9 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat1.x = max((-u_xlat0.w), u_xlat0.z);
    u_xlat1.x = (-u_xlat0.z) + u_xlat1.x;
    gl_Position.z = unity_LightShadowBias.y * u_xlat1.x + u_xlat0.z;
    gl_Position.xyw = u_xlat0.xyw;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
layout(location = 0) out highp vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "SHADOWS_DEPTH" }
"#ifdef VERTEX
#version 300 es
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_LightShadowBias;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	int unity_BaseInstanceID;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
vec3 u_xlat2;
bool u_xlatb3;
float u_xlat6;
float u_xlat9;
void main()
{
    u_xlati0 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0 = int(u_xlati0 << (3 & int(0x1F)));
    u_xlat1 = in_POSITION0.yyyy * unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3] * in_POSITION0.wwww + u_xlat1;
    u_xlatb3 = unity_LightShadowBias.z!=0.0;
    if(u_xlatb3){
        u_xlat2.x = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz);
        u_xlat2.y = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz);
        u_xlat2.z = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz);
        u_xlat0.x = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat0.x = inversesqrt(u_xlat0.x);
        u_xlat0.xyz = u_xlat0.xxx * u_xlat2.xyz;
        u_xlat2.xyz = (-u_xlat1.xyz) * _WorldSpaceLightPos0.www + _WorldSpaceLightPos0.xyz;
        u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat9 = inversesqrt(u_xlat9);
        u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
        u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
        u_xlat9 = (-u_xlat9) * u_xlat9 + 1.0;
        u_xlat9 = sqrt(u_xlat9);
        u_xlat9 = u_xlat9 * unity_LightShadowBias.z;
        u_xlat1.xyz = (-u_xlat0.xyz) * vec3(u_xlat9) + u_xlat1.xyz;
    }
    u_xlat0 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    u_xlat1.x = unity_LightShadowBias.x / u_xlat0.w;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.z + u_xlat1.x;
    u_xlat1.x = max((-u_xlat0.w), u_xlat6);
    u_xlat1.x = (-u_xlat6) + u_xlat1.x;
    gl_Position.z = unity_LightShadowBias.y * u_xlat1.x + u_xlat6;
    gl_Position.xyw = u_xlat0.xyw;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
layout(location = 0) out highp vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SHADOWS_DEPTH" }
"// 2011 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "SHADOWS_DEPTH" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_LightShadowBias;
uniform 	int unity_BaseInstanceID;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bool u_xlatb3;
float u_xlat6;
float u_xlat9;
void main()
{
    u_xlati0 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0 = int(u_xlati0 << (3 & int(0x1F)));
    u_xlat1 = in_POSITION0.yyyy * unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3] * in_POSITION0.wwww + u_xlat1;
    u_xlatb3 = unity_LightShadowBias.z!=0.0;
    if(u_xlatb3){
        u_xlat2.x = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz);
        u_xlat2.y = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz);
        u_xlat2.z = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz);
        u_xlat0.x = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat0.x = inversesqrt(u_xlat0.x);
        u_xlat0.xyz = u_xlat0.xxx * u_xlat2.xyz;
        u_xlat2.xyz = (-u_xlat1.xyz) * _WorldSpaceLightPos0.www + _WorldSpaceLightPos0.xyz;
        u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat9 = inversesqrt(u_xlat9);
        u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
        u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
        u_xlat9 = (-u_xlat9) * u_xlat9 + 1.0;
        u_xlat9 = sqrt(u_xlat9);
        u_xlat9 = u_xlat9 * unity_LightShadowBias.z;
        u_xlat1.xyz = (-u_xlat0.xyz) * vec3(u_xlat9) + u_xlat1.xyz;
    }
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat1.x = unity_LightShadowBias.x / u_xlat0.w;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.z + u_xlat1.x;
    u_xlat1.x = max((-u_xlat0.w), u_xlat6);
    u_xlat1.x = (-u_xlat6) + u_xlat1.x;
    gl_Position.z = unity_LightShadowBias.y * u_xlat1.x + u_xlat6;
    gl_Position.xyw = u_xlat0.xyw;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
layout(location = 0) out highp vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SHADOWS_DEPTH" "STEREO_MULTIVIEW_ON" }
"// 2318 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "SHADOWS_CUBE" }
"#ifdef VERTEX
#version 300 es
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_LightShadowBias;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	int unity_BaseInstanceID;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
vec3 u_xlat2;
bool u_xlatb3;
float u_xlat9;
void main()
{
    u_xlati0 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0 = int(u_xlati0 << (3 & int(0x1F)));
    u_xlat1 = in_POSITION0.yyyy * unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3] * in_POSITION0.wwww + u_xlat1;
    u_xlatb3 = unity_LightShadowBias.z!=0.0;
    if(u_xlatb3){
        u_xlat2.x = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz);
        u_xlat2.y = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz);
        u_xlat2.z = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz);
        u_xlat0.x = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat0.x = inversesqrt(u_xlat0.x);
        u_xlat0.xyz = u_xlat0.xxx * u_xlat2.xyz;
        u_xlat2.xyz = (-u_xlat1.xyz) * _WorldSpaceLightPos0.www + _WorldSpaceLightPos0.xyz;
        u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat9 = inversesqrt(u_xlat9);
        u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
        u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
        u_xlat9 = (-u_xlat9) * u_xlat9 + 1.0;
        u_xlat9 = sqrt(u_xlat9);
        u_xlat9 = u_xlat9 * unity_LightShadowBias.z;
        u_xlat1.xyz = (-u_xlat0.xyz) * vec3(u_xlat9) + u_xlat1.xyz;
    }
    u_xlat0 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    u_xlat1.x = max((-u_xlat0.w), u_xlat0.z);
    u_xlat1.x = (-u_xlat0.z) + u_xlat1.x;
    gl_Position.z = unity_LightShadowBias.y * u_xlat1.x + u_xlat0.z;
    gl_Position.xyw = u_xlat0.xyw;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
layout(location = 0) out highp vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SHADOWS_CUBE" }
"// 1901 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "SHADOWS_CUBE" "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_LightShadowBias;
uniform 	int unity_BaseInstanceID;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3 Xhlslcc_UnusedXunity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
int u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bool u_xlatb3;
float u_xlat9;
void main()
{
    u_xlati0 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0 = int(u_xlati0 << (3 & int(0x1F)));
    u_xlat1 = in_POSITION0.yyyy * unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3] * in_POSITION0.wwww + u_xlat1;
    u_xlatb3 = unity_LightShadowBias.z!=0.0;
    if(u_xlatb3){
        u_xlat2.x = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz);
        u_xlat2.y = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz);
        u_xlat2.z = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz);
        u_xlat0.x = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat0.x = inversesqrt(u_xlat0.x);
        u_xlat0.xyz = u_xlat0.xxx * u_xlat2.xyz;
        u_xlat2.xyz = (-u_xlat1.xyz) * _WorldSpaceLightPos0.www + _WorldSpaceLightPos0.xyz;
        u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
        u_xlat9 = inversesqrt(u_xlat9);
        u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
        u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
        u_xlat9 = (-u_xlat9) * u_xlat9 + 1.0;
        u_xlat9 = sqrt(u_xlat9);
        u_xlat9 = u_xlat9 * unity_LightShadowBias.z;
        u_xlat1.xyz = (-u_xlat0.xyz) * vec3(u_xlat9) + u_xlat1.xyz;
    }
    u_xlati0 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 2)] * u_xlat1.zzzz + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati0 + 3)] * u_xlat1.wwww + u_xlat2;
    u_xlat1.x = max((-u_xlat0.w), u_xlat0.z);
    u_xlat1.x = (-u_xlat0.z) + u_xlat1.x;
    gl_Position.z = unity_LightShadowBias.y * u_xlat1.x + u_xlat0.z;
    gl_Position.xyw = u_xlat0.xyw;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
layout(location = 0) out highp vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "SHADOWS_CUBE" "STEREO_MULTIVIEW_ON" }
"// 2208 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "SHADOWS_DEPTH" }
"// 2117 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "SHADOWS_DEPTH" "STEREO_MULTIVIEW_ON" }
"// 2499 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "SHADOWS_CUBE" }
"// 2009 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "INSTANCING_ON" "SHADOWS_CUBE" "STEREO_MULTIVIEW_ON" }
"// 2390 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}