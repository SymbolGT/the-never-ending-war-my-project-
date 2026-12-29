//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "War/Rain" {
Properties {

_MainTex ("Drops", 2D) = "white" { }

_Cover ("Cover Height", 2D) = "black" { }

_CoverArea ("Cover Area", Vector) = (0,0,1,1)

_Tint ("Tint", Color) = (0.86,0.9,0.94,1)

_Near ("Near Drops", Range(0, 1)) = 0.36000001430511475

_Far ("Far Sheets", Range(0, 1)) = 0.20000000298023224

_Splash ("Splashes", Range(0, 1)) = 0.6000000238418579

_NearBox ("Near Box", Vector) = (13,11,13,0)

_FarBox ("Far Box", Vector) = (40,17,40,0)

_SplashBox ("Splash Box", Float) = 13.0

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+100" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Transparent+100" "RenderType" = "Transparent" }
 ZWrite Off
 Cull Off
  GpuProgramID 20886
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
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 unity_FogColor;
uniform 	vec4 _CoverArea;
uniform 	mediump vec4 _Tint;
uniform 	float _Near;
uniform 	float _Far;
uniform 	float _Splash;
uniform 	vec4 _NearBox;
uniform 	vec4 _FarBox;
uniform 	float _SplashBox;
uniform 	vec4 _RainCenter;
uniform 	vec4 _RainWind;
uniform 	float _RainClock;
UNITY_LOCATION(1) uniform highp sampler2D _Cover;
in highp vec4 in_TANGENT0;
in highp vec3 in_NORMAL0;
out highp vec3 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
float u_xlat0;
bvec2 u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec4 u_xlat6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
bool u_xlatb9;
float u_xlat10;
float u_xlat11;
vec2 u_xlat16;
vec2 u_xlat18;
bool u_xlatb18;
vec2 u_xlat19;
vec2 u_xlat20;
float u_xlat27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
void main()
{
    u_xlatb0.xy = lessThan(vec4(1.5, 0.5, 0.0, 0.0), in_NORMAL0.zzzz).xy;
    if(u_xlatb0.x){
        u_xlat0 = in_TANGENT0.y * 7.0;
        u_xlat18.xy = in_TANGENT0.ww * vec2(0.899999976, 0.0900000036) + vec2(2.0999999, 0.075000003);
        u_xlat0 = _RainClock * u_xlat18.x + u_xlat0;
        u_xlat1.xz = floor(vec2(u_xlat0));
        u_xlat0 = u_xlat0 + (-u_xlat1.z);
        u_xlat1.y = in_TANGENT0.w;
        u_xlat1.xyz = u_xlat1.xyz * vec3(0.103100002, 93.8330002, 0.0973000005);
        u_xlat1.xyz = fract(u_xlat1.xyz);
        u_xlat2.xyz = u_xlat1.yzx + vec3(33.3300018, 33.3300018, 33.3300018);
        u_xlat18.x = dot(u_xlat1.xyz, u_xlat2.xyz);
        u_xlat1.xyz = u_xlat18.xxx + u_xlat1.xyz;
        u_xlat1.xw = u_xlat1.yz + u_xlat1.xx;
        u_xlat1.xy = u_xlat1.zy * u_xlat1.xw;
        u_xlat1.xy = fract(u_xlat1.xy);
        u_xlat1.xy = u_xlat1.xy + in_TANGENT0.xz;
        u_xlat19.xy = u_xlat1.xy * vec2(_SplashBox);
        u_xlat1.xy = u_xlat1.xy * vec2(_SplashBox) + (-_RainCenter.xz);
        u_xlat1.xy = u_xlat1.xy / vec2(_SplashBox);
        u_xlat1.xy = u_xlat1.xy + vec2(0.5, 0.5);
        u_xlat1.xy = floor(u_xlat1.xy);
        u_xlat1.xz = (-vec2(_SplashBox)) * u_xlat1.xy + u_xlat19.xy;
        u_xlat2.xy = u_xlat1.xz + (-_CoverArea.xy);
        u_xlat2.xy = u_xlat2.xy / _CoverArea.zw;
        u_xlat1.y = textureLod(_Cover, u_xlat2.xy, 0.0).x;
        u_xlat2.xy = u_xlat1.xz + (-_RainCenter.xz);
        u_xlat3.x = u_xlat2.y + 9.99999975e-05;
        u_xlat3.y = 9.99999975e-05;
        u_xlat3.z = (-u_xlat2.x) + 9.99999975e-05;
        u_xlat18.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat18.x = inversesqrt(u_xlat18.x);
        u_xlat3.xyz = u_xlat18.xxx * u_xlat3.xyz;
        u_xlat18.x = u_xlat0 * 4.0;
        u_xlat28 = u_xlat0 * 0.5 + 0.800000012;
        u_xlat4.x = u_xlat18.y * u_xlat28;
        u_xlat20.xy = in_NORMAL0.xy + vec2(-0.5, -0.200000003);
        u_xlat3.xyz = u_xlat20.xxx * u_xlat3.xyz;
        u_xlat1.xzw = u_xlat3.xyz * u_xlat4.xxx + u_xlat1.xyz;
        u_xlat4.y = float(1.0);
        u_xlat4.z = float(0.0);
        u_xlat3.xyz = u_xlat20.yyy * u_xlat4.xyx;
        u_xlat1.xzw = u_xlat3.xyz * u_xlat4.zxz + u_xlat1.xzw;
        u_xlat18.x = floor(u_xlat18.x);
        u_xlat18.x = min(u_xlat18.x, 3.0);
        u_xlat20.xy = in_NORMAL0.xy * vec2(0.899999976, 0.899999976) + vec2(0.0500000007, 0.0500000007);
        u_xlat18.x = u_xlat18.x * 0.5;
        u_xlatb27 = u_xlat18.x>=(-u_xlat18.x);
        u_xlat3.x = fract(abs(u_xlat18.x));
        u_xlat27 = (u_xlatb27) ? u_xlat3.x : (-u_xlat3.x);
        u_xlat27 = u_xlat27 * 2.0 + u_xlat20.x;
        vs_TEXCOORD0.x = u_xlat27 * 0.25 + 0.5;
        u_xlat18.x = floor(u_xlat18.x);
        u_xlat18.x = (-u_xlat18.x) + u_xlat20.y;
        u_xlat18.x = u_xlat18.x + 1.0;
        vs_TEXCOORD0.y = u_xlat18.x * 0.25;
        u_xlat0 = (-u_xlat0) * u_xlat0 + 1.0;
        u_xlat0 = u_xlat0 * _Splash;
        u_xlat18.x = _SplashBox * 0.5;
        u_xlat18.xy = abs(u_xlat2.xy) / u_xlat18.xx;
        u_xlat18.x = max(u_xlat18.y, u_xlat18.x);
        u_xlat18.x = (-u_xlat18.x) + 1.0;
        u_xlat18.x = u_xlat18.x * 5.0;
        u_xlat18.x = clamp(u_xlat18.x, 0.0, 1.0);
        u_xlat0 = u_xlat18.x * u_xlat0;
        u_xlat18.x = _RainCenter.y + 0.600000024;
        u_xlatb18 = u_xlat18.x>=u_xlat1.y;
        u_xlat18.x = u_xlatb18 ? 1.0 : float(0.0);
        u_xlat0 = u_xlat18.x * u_xlat0;
    } else {
        u_xlatb18 = 0.5<in_NORMAL0.z;
        u_xlat2.xyz = (bool(u_xlatb18)) ? _FarBox.xyz : _NearBox.xyz;
        u_xlat27 = in_TANGENT0.w * 37.0;
        u_xlat3.xy = in_TANGENT0.ww * vec2(0.340000004, 0.400000006) + vec2(0.340000004, 0.600000024);
        u_xlat4.xz = _RainWind.xz;
        u_xlat4.y = in_TANGENT0.w * -2.75999999 + -7.91200018;
        u_xlat5.xyz = u_xlat4.xyz * vec3(_RainClock);
        u_xlat5.xyz = in_TANGENT0.xyz * u_xlat2.xyz + u_xlat5.xyz;
        u_xlat6.xyz = u_xlat5.xyz + (-_RainCenter.xyz);
        u_xlat6.xyz = u_xlat6.xyz / u_xlat2.xyz;
        u_xlat6.xyz = u_xlat6.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat6.xyz = floor(u_xlat6.xyz);
        u_xlat5.xyz = (-u_xlat2.xyz) * u_xlat6.xyz + u_xlat5.xyz;
        u_xlat6.xyz = u_xlat5.yzx + (-_RainCenter.yzx);
        u_xlat10 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat10 = sqrt(u_xlat10);
        u_xlat11 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11 = inversesqrt(u_xlat11);
        u_xlat4.xyz = vec3(u_xlat11) * u_xlat4.xyz;
        u_xlat7.xyz = u_xlat6.xyz * u_xlat4.zxy;
        u_xlat7.xyz = u_xlat4.yzx * u_xlat6.yzx + (-u_xlat7.xyz);
        u_xlat7.xyz = u_xlat7.xyz + vec3(9.99999975e-05, 9.99999975e-05, 9.99999975e-05);
        u_xlat11 = dot(u_xlat7.xyz, u_xlat7.xyz);
        u_xlat11 = inversesqrt(u_xlat11);
        u_xlat7.xyz = vec3(u_xlat11) * u_xlat7.xyz;
        u_xlat11 = u_xlat10 * 0.00179999997 + 0.00350000011;
        u_xlat11 = (u_xlatb18) ? 1.10000002 : u_xlat11;
        u_xlat29 = (u_xlatb18) ? 4.19999981 : u_xlat3.x;
        u_xlat3.x = in_NORMAL0.x + -0.5;
        u_xlat3.xzw = u_xlat3.xxx * u_xlat7.xyz;
        u_xlat3.xzw = u_xlat3.xzw * vec3(u_xlat11) + u_xlat5.xyz;
        u_xlat7.xyz = u_xlat4.xyz * in_NORMAL0.yyy;
        u_xlat3.xzw = (-u_xlat7.xyz) * vec3(u_xlat29) + u_xlat3.xzw;
        u_xlat6.xw = u_xlat3.xw + (-_CoverArea.xy);
        u_xlat6.xw = u_xlat6.xw / _CoverArea.zw;
        u_xlat11 = textureLod(_Cover, u_xlat6.xw, 0.0).x;
        u_xlat11 = (-u_xlat3.z) + u_xlat11;
        u_xlat11 = u_xlat11 / u_xlat29;
        u_xlat11 = clamp(u_xlat11, 0.0, 1.0);
        u_xlat4.xzw = vec3(u_xlat11) * u_xlat4.xyz;
        u_xlat4.xzw = vec3(u_xlat29) * u_xlat4.xzw;
        u_xlat11 = (-in_NORMAL0.y) + 1.0;
        u_xlat1.xzw = (-u_xlat4.xzw) * vec3(u_xlat11) + u_xlat3.xzw;
        u_xlat27 = fract(u_xlat27);
        u_xlat27 = u_xlat27 * 4.0;
        u_xlat27 = floor(u_xlat27);
        u_xlat27 = u_xlat27 * 0.0625 + 0.0299999993;
        u_xlat16.x = in_NORMAL0.x * 0.219999999 + u_xlat27;
        u_xlat3.xz = in_NORMAL0.xy * vec2(0.125, 0.5) + vec2(0.5, 0.5);
        u_xlat16.y = in_NORMAL0.y;
        u_xlat7.yz = (bool(u_xlatb18)) ? u_xlat16.xy : u_xlat3.xz;
        u_xlatb27 = 0.5<in_TANGENT0.w;
        u_xlatb27 = u_xlatb27 && u_xlatb18;
        u_xlat11 = (-u_xlat7.y) + 0.5;
        u_xlat7.x = (u_xlatb27) ? u_xlat11 : u_xlat7.y;
        u_xlat3.xz = u_xlat5.xz + (-_CoverArea.xy);
        u_xlat3.xz = u_xlat3.xz / _CoverArea.zw;
        u_xlat27 = textureLod(_Cover, u_xlat3.xz, 0.0).x;
        u_xlat11 = (-u_xlat4.y) * u_xlat29 + u_xlat5.y;
        u_xlatb27 = u_xlat11<u_xlat27;
        u_xlat2.xy = u_xlat2.xz * vec2(0.5, 0.5);
        u_xlat2.xy = abs(u_xlat6.zy) / u_xlat2.xy;
        u_xlat2.x = max(u_xlat2.y, u_xlat2.x);
        u_xlat2.x = (-u_xlat2.x) + 1.0;
        u_xlat2.x = u_xlat2.x * 5.0;
        u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
        u_xlat27 = (u_xlatb27) ? 0.0 : u_xlat2.x;
        u_xlat2.xy = vec2(u_xlat10) + vec2(-6.5, -1.10000002);
        u_xlat2.xy = u_xlat2.xy * vec2(0.200000003, 0.800000012);
        u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
        u_xlat2.xy = u_xlat2.xy * vec2(_Far, _Near);
        u_xlat10 = u_xlat3.y * u_xlat2.y;
        u_xlat18.x = (u_xlatb18) ? u_xlat2.x : u_xlat10;
        u_xlat0 = u_xlat18.x * u_xlat27;
        vs_TEXCOORD0.xy = u_xlat7.xz;
    }
    u_xlat0 = u_xlat0 * _RainCenter.w;
    u_xlatb18 = 0.00400000019<u_xlat0;
    u_xlat2 = u_xlat1.zzzz * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = (bool(u_xlatb18)) ? u_xlat1 : vec4(2.0, 2.0, 2.0, 1.0);
    u_xlatb18 = in_NORMAL0.z<1.5;
    u_xlatb9 = u_xlatb18 && u_xlatb0.y;
    vs_TEXCOORD0.z = (u_xlatb9) ? in_NORMAL0.x : 0.5;
    u_xlat16_8.xyz = (-unity_FogColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_8.xyz = u_xlat16_8.xyz * vec3(0.5, 0.5, 0.5) + unity_FogColor.xyz;
    vs_COLOR0.xyz = u_xlat16_8.xyz * _Tint.xyz;
    vs_COLOR0.w = u_xlat0;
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
in highp  vec3 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump float u_xlat16_1;
void main()
{
    u_xlat0 = (-vs_TEXCOORD0.z) + 1.0;
    u_xlat0 = min(u_xlat0, vs_TEXCOORD0.z);
    u_xlat0 = u_xlat0 * 4.0;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat0 = u_xlat0 * u_xlat16_1;
    u_xlat0 = u_xlat0 * vs_COLOR0.w;
    SV_Target0.w = u_xlat0;
    SV_Target0.xyz = vs_COLOR0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 7282 bytes of SPIR-V for Vulkan, which is not text"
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
uniform 	mediump vec4 unity_FogColor;
uniform 	vec4 _CoverArea;
uniform 	mediump vec4 _Tint;
uniform 	float _Near;
uniform 	float _Far;
uniform 	float _Splash;
uniform 	vec4 _NearBox;
uniform 	vec4 _FarBox;
uniform 	float _SplashBox;
uniform 	vec4 _RainCenter;
uniform 	vec4 _RainWind;
uniform 	float _RainClock;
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
UNITY_LOCATION(1) uniform highp sampler2D _Cover;
in highp vec4 in_TANGENT0;
in highp vec3 in_NORMAL0;
out highp vec3 vs_TEXCOORD0;
out mediump vec4 vs_COLOR0;
flat out highp uint vs_BLENDINDICES0;
float u_xlat0;
bvec2 u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec4 u_xlat6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
bool u_xlatb9;
float u_xlat10;
float u_xlat11;
vec2 u_xlat16;
vec2 u_xlat18;
bool u_xlatb18;
vec2 u_xlat19;
vec2 u_xlat20;
float u_xlat27;
int u_xlati27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
void main()
{
    u_xlatb0.xy = lessThan(vec4(1.5, 0.5, 0.0, 0.0), in_NORMAL0.zzzz).xy;
    if(u_xlatb0.x){
        u_xlat0 = in_TANGENT0.y * 7.0;
        u_xlat18.xy = in_TANGENT0.ww * vec2(0.899999976, 0.0900000036) + vec2(2.0999999, 0.075000003);
        u_xlat0 = _RainClock * u_xlat18.x + u_xlat0;
        u_xlat1.xz = floor(vec2(u_xlat0));
        u_xlat0 = u_xlat0 + (-u_xlat1.z);
        u_xlat1.y = in_TANGENT0.w;
        u_xlat1.xyz = u_xlat1.xyz * vec3(0.103100002, 93.8330002, 0.0973000005);
        u_xlat1.xyz = fract(u_xlat1.xyz);
        u_xlat2.xyz = u_xlat1.yzx + vec3(33.3300018, 33.3300018, 33.3300018);
        u_xlat18.x = dot(u_xlat1.xyz, u_xlat2.xyz);
        u_xlat1.xyz = u_xlat18.xxx + u_xlat1.xyz;
        u_xlat1.xw = u_xlat1.yz + u_xlat1.xx;
        u_xlat1.xy = u_xlat1.zy * u_xlat1.xw;
        u_xlat1.xy = fract(u_xlat1.xy);
        u_xlat1.xy = u_xlat1.xy + in_TANGENT0.xz;
        u_xlat19.xy = u_xlat1.xy * vec2(_SplashBox);
        u_xlat1.xy = u_xlat1.xy * vec2(_SplashBox) + (-_RainCenter.xz);
        u_xlat1.xy = u_xlat1.xy / vec2(_SplashBox);
        u_xlat1.xy = u_xlat1.xy + vec2(0.5, 0.5);
        u_xlat1.xy = floor(u_xlat1.xy);
        u_xlat1.xz = (-vec2(_SplashBox)) * u_xlat1.xy + u_xlat19.xy;
        u_xlat2.xy = u_xlat1.xz + (-_CoverArea.xy);
        u_xlat2.xy = u_xlat2.xy / _CoverArea.zw;
        u_xlat1.y = textureLod(_Cover, u_xlat2.xy, 0.0).x;
        u_xlat2.xy = u_xlat1.xz + (-_RainCenter.xz);
        u_xlat3.x = u_xlat2.y + 9.99999975e-05;
        u_xlat3.y = 9.99999975e-05;
        u_xlat3.z = (-u_xlat2.x) + 9.99999975e-05;
        u_xlat18.x = dot(u_xlat3.xyz, u_xlat3.xyz);
        u_xlat18.x = inversesqrt(u_xlat18.x);
        u_xlat3.xyz = u_xlat18.xxx * u_xlat3.xyz;
        u_xlat18.x = u_xlat0 * 4.0;
        u_xlat28 = u_xlat0 * 0.5 + 0.800000012;
        u_xlat4.x = u_xlat18.y * u_xlat28;
        u_xlat20.xy = in_NORMAL0.xy + vec2(-0.5, -0.200000003);
        u_xlat3.xyz = u_xlat20.xxx * u_xlat3.xyz;
        u_xlat1.xzw = u_xlat3.xyz * u_xlat4.xxx + u_xlat1.xyz;
        u_xlat4.y = float(1.0);
        u_xlat4.z = float(0.0);
        u_xlat3.xyz = u_xlat20.yyy * u_xlat4.xyx;
        u_xlat1.xzw = u_xlat3.xyz * u_xlat4.zxz + u_xlat1.xzw;
        u_xlat18.x = floor(u_xlat18.x);
        u_xlat18.x = min(u_xlat18.x, 3.0);
        u_xlat20.xy = in_NORMAL0.xy * vec2(0.899999976, 0.899999976) + vec2(0.0500000007, 0.0500000007);
        u_xlat18.x = u_xlat18.x * 0.5;
        u_xlatb27 = u_xlat18.x>=(-u_xlat18.x);
        u_xlat3.x = fract(abs(u_xlat18.x));
        u_xlat27 = (u_xlatb27) ? u_xlat3.x : (-u_xlat3.x);
        u_xlat27 = u_xlat27 * 2.0 + u_xlat20.x;
        vs_TEXCOORD0.x = u_xlat27 * 0.25 + 0.5;
        u_xlat18.x = floor(u_xlat18.x);
        u_xlat18.x = (-u_xlat18.x) + u_xlat20.y;
        u_xlat18.x = u_xlat18.x + 1.0;
        vs_TEXCOORD0.y = u_xlat18.x * 0.25;
        u_xlat0 = (-u_xlat0) * u_xlat0 + 1.0;
        u_xlat0 = u_xlat0 * _Splash;
        u_xlat18.x = _SplashBox * 0.5;
        u_xlat18.xy = abs(u_xlat2.xy) / u_xlat18.xx;
        u_xlat18.x = max(u_xlat18.y, u_xlat18.x);
        u_xlat18.x = (-u_xlat18.x) + 1.0;
        u_xlat18.x = u_xlat18.x * 5.0;
        u_xlat18.x = clamp(u_xlat18.x, 0.0, 1.0);
        u_xlat0 = u_xlat18.x * u_xlat0;
        u_xlat18.x = _RainCenter.y + 0.600000024;
        u_xlatb18 = u_xlat18.x>=u_xlat1.y;
        u_xlat18.x = u_xlatb18 ? 1.0 : float(0.0);
        u_xlat0 = u_xlat18.x * u_xlat0;
    } else {
        u_xlatb18 = 0.5<in_NORMAL0.z;
        u_xlat2.xyz = (bool(u_xlatb18)) ? _FarBox.xyz : _NearBox.xyz;
        u_xlat27 = in_TANGENT0.w * 37.0;
        u_xlat3.xy = in_TANGENT0.ww * vec2(0.340000004, 0.400000006) + vec2(0.340000004, 0.600000024);
        u_xlat4.xz = _RainWind.xz;
        u_xlat4.y = in_TANGENT0.w * -2.75999999 + -7.91200018;
        u_xlat5.xyz = u_xlat4.xyz * vec3(_RainClock);
        u_xlat5.xyz = in_TANGENT0.xyz * u_xlat2.xyz + u_xlat5.xyz;
        u_xlat6.xyz = u_xlat5.xyz + (-_RainCenter.xyz);
        u_xlat6.xyz = u_xlat6.xyz / u_xlat2.xyz;
        u_xlat6.xyz = u_xlat6.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat6.xyz = floor(u_xlat6.xyz);
        u_xlat5.xyz = (-u_xlat2.xyz) * u_xlat6.xyz + u_xlat5.xyz;
        u_xlat6.xyz = u_xlat5.yzx + (-_RainCenter.yzx);
        u_xlat10 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat10 = sqrt(u_xlat10);
        u_xlat11 = dot(u_xlat4.xyz, u_xlat4.xyz);
        u_xlat11 = inversesqrt(u_xlat11);
        u_xlat4.xyz = vec3(u_xlat11) * u_xlat4.xyz;
        u_xlat7.xyz = u_xlat6.xyz * u_xlat4.zxy;
        u_xlat7.xyz = u_xlat4.yzx * u_xlat6.yzx + (-u_xlat7.xyz);
        u_xlat7.xyz = u_xlat7.xyz + vec3(9.99999975e-05, 9.99999975e-05, 9.99999975e-05);
        u_xlat11 = dot(u_xlat7.xyz, u_xlat7.xyz);
        u_xlat11 = inversesqrt(u_xlat11);
        u_xlat7.xyz = vec3(u_xlat11) * u_xlat7.xyz;
        u_xlat11 = u_xlat10 * 0.00179999997 + 0.00350000011;
        u_xlat11 = (u_xlatb18) ? 1.10000002 : u_xlat11;
        u_xlat29 = (u_xlatb18) ? 4.19999981 : u_xlat3.x;
        u_xlat3.x = in_NORMAL0.x + -0.5;
        u_xlat3.xzw = u_xlat3.xxx * u_xlat7.xyz;
        u_xlat3.xzw = u_xlat3.xzw * vec3(u_xlat11) + u_xlat5.xyz;
        u_xlat7.xyz = u_xlat4.xyz * in_NORMAL0.yyy;
        u_xlat3.xzw = (-u_xlat7.xyz) * vec3(u_xlat29) + u_xlat3.xzw;
        u_xlat6.xw = u_xlat3.xw + (-_CoverArea.xy);
        u_xlat6.xw = u_xlat6.xw / _CoverArea.zw;
        u_xlat11 = textureLod(_Cover, u_xlat6.xw, 0.0).x;
        u_xlat11 = (-u_xlat3.z) + u_xlat11;
        u_xlat11 = u_xlat11 / u_xlat29;
        u_xlat11 = clamp(u_xlat11, 0.0, 1.0);
        u_xlat4.xzw = vec3(u_xlat11) * u_xlat4.xyz;
        u_xlat4.xzw = vec3(u_xlat29) * u_xlat4.xzw;
        u_xlat11 = (-in_NORMAL0.y) + 1.0;
        u_xlat1.xzw = (-u_xlat4.xzw) * vec3(u_xlat11) + u_xlat3.xzw;
        u_xlat27 = fract(u_xlat27);
        u_xlat27 = u_xlat27 * 4.0;
        u_xlat27 = floor(u_xlat27);
        u_xlat27 = u_xlat27 * 0.0625 + 0.0299999993;
        u_xlat16.x = in_NORMAL0.x * 0.219999999 + u_xlat27;
        u_xlat3.xz = in_NORMAL0.xy * vec2(0.125, 0.5) + vec2(0.5, 0.5);
        u_xlat16.y = in_NORMAL0.y;
        u_xlat7.yz = (bool(u_xlatb18)) ? u_xlat16.xy : u_xlat3.xz;
        u_xlatb27 = 0.5<in_TANGENT0.w;
        u_xlatb27 = u_xlatb27 && u_xlatb18;
        u_xlat11 = (-u_xlat7.y) + 0.5;
        u_xlat7.x = (u_xlatb27) ? u_xlat11 : u_xlat7.y;
        u_xlat3.xz = u_xlat5.xz + (-_CoverArea.xy);
        u_xlat3.xz = u_xlat3.xz / _CoverArea.zw;
        u_xlat27 = textureLod(_Cover, u_xlat3.xz, 0.0).x;
        u_xlat11 = (-u_xlat4.y) * u_xlat29 + u_xlat5.y;
        u_xlatb27 = u_xlat11<u_xlat27;
        u_xlat2.xy = u_xlat2.xz * vec2(0.5, 0.5);
        u_xlat2.xy = abs(u_xlat6.zy) / u_xlat2.xy;
        u_xlat2.x = max(u_xlat2.y, u_xlat2.x);
        u_xlat2.x = (-u_xlat2.x) + 1.0;
        u_xlat2.x = u_xlat2.x * 5.0;
        u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
        u_xlat27 = (u_xlatb27) ? 0.0 : u_xlat2.x;
        u_xlat2.xy = vec2(u_xlat10) + vec2(-6.5, -1.10000002);
        u_xlat2.xy = u_xlat2.xy * vec2(0.200000003, 0.800000012);
        u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
        u_xlat2.xy = u_xlat2.xy * vec2(_Far, _Near);
        u_xlat10 = u_xlat3.y * u_xlat2.y;
        u_xlat18.x = (u_xlatb18) ? u_xlat2.x : u_xlat10;
        u_xlat0 = u_xlat18.x * u_xlat27;
        vs_TEXCOORD0.xy = u_xlat7.xz;
    }
    u_xlat0 = u_xlat0 * _RainCenter.w;
    u_xlatb18 = 0.00400000019<u_xlat0;
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat2 = u_xlat1.zzzz * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat1.xxxx + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    gl_Position = (bool(u_xlatb18)) ? u_xlat1 : vec4(2.0, 2.0, 2.0, 1.0);
    u_xlatb18 = in_NORMAL0.z<1.5;
    u_xlatb9 = u_xlatb18 && u_xlatb0.y;
    vs_TEXCOORD0.z = (u_xlatb9) ? in_NORMAL0.x : 0.5;
    u_xlat16_8.xyz = (-unity_FogColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_8.xyz = u_xlat16_8.xyz * vec3(0.5, 0.5, 0.5) + unity_FogColor.xyz;
    vs_COLOR0.xyz = u_xlat16_8.xyz * _Tint.xyz;
    vs_COLOR0.w = u_xlat0;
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
in highp  vec3 vs_TEXCOORD0;
in mediump  vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump float u_xlat16_1;
void main()
{
    u_xlat0 = (-vs_TEXCOORD0.z) + 1.0;
    u_xlat0 = min(u_xlat0, vs_TEXCOORD0.z);
    u_xlat0 = u_xlat0 * 4.0;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat0 = u_xlat0 * u_xlat16_1;
    u_xlat0 = u_xlat0 * vs_COLOR0.w;
    SV_Target0.w = u_xlat0;
    SV_Target0.xyz = vs_COLOR0.xyz;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 7579 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
}